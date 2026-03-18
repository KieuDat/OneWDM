using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.ChamCong;

[Authorize(Policy = "report.view")]
public class ChamCongReportController : BaseController
{
    private readonly ApplicationDbContext _context;
    public ChamCongReportController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? congKyId, string? phongBanId)
    {
        var congKys = await _context.CongKy
            .Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan)
            .OrderByDescending(c => c.TuNgay).ToListAsync();
        var phongBans = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();

        ViewBag.CongKys = congKys;
        ViewBag.PhongBans = phongBans;
        ViewBag.SelectedCongKyId = congKyId;
        ViewBag.SelectedPhongBanId = phongBanId;
        ViewData["Title"] = "Báo cáo chấm công";
        return View();
    }

    [Authorize(Policy = "report.export")]
    public async Task<IActionResult> Export(string? congKyId, string? phongBanId)
    {
        var congKy = string.IsNullOrEmpty(congKyId)
            ? await _context.CongKy.OrderByDescending(c => c.TuNgay).FirstOrDefaultAsync()
            : await _context.CongKy.FindAsync(congKyId);

        if (congKy == null)
            return BadRequest("Không tìm thấy công kỳ");

        // Query attendance data
        var query = _context.CongNhat
            .Include(cn => cn.User)
            .Include(cn => cn.CaLamViec)
            .Where(cn => cn.CongKyId == congKy.Id);

        if (!string.IsNullOrEmpty(phongBanId))
            query = query.Where(cn => cn.PhongBanId == phongBanId);

        var records = await query.OrderBy(cn => cn.User!.FullName).ThenBy(cn => cn.NgayLamViec).ToListAsync();

        // Also get extra work
        var extraQuery = _context.CongDotXuat
            .Include(c => c.User)
            .Where(c => c.CongKyId == congKy.Id);
        if (!string.IsNullOrEmpty(phongBanId))
        {
            var pbUserIds = await _context.UserPhongBan
                .Where(up => up.PhongBanId == phongBanId && up.IsActive)
                .Select(up => up.UserId).ToListAsync();
            extraQuery = extraQuery.Where(c => pbUserIds.Contains(c.UserId));
        }
        var extraRecords = await extraQuery.ToListAsync();

        // Get date range
        var startDate = congKy.TuNgay;
        var endDate = congKy.DenNgay;
        var dateRange = new List<DateOnly>();
        for (var d = startDate; d <= endDate; d = d.AddDays(1)) dateRange.Add(d);

        // Group by user
        var groupedByUser = records.GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());
        var extraByUser = extraRecords.GroupBy(r => r.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Get all users in this period
        var userIds = groupedByUser.Keys.Union(extraByUser.Keys).ToHashSet();
        var users = await _context.User
            .Include(u => u.UserPhongBans).ThenInclude(up => up.PhongBan)
            .Include(u => u.ChucVu)
            .Where(u => userIds.Contains(u.Id))
            .OrderBy(u => u.FullName)
            .ToListAsync();

        // --- Build Excel ---
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Bảng chấm công");

        // ---- Header block ----
        var title = $"BẢNG CHẤM CÔNG - {congKy.Ten ?? $"{startDate:dd/MM/yyyy} - {endDate:dd/MM/yyyy}"}";
        ws.Cell(1, 1).Value = title;
        ws.Range(1, 1, 1, 6 + dateRange.Count).Merge();
        var titleCell = ws.Cell(1, 1);
        titleCell.Style.Font.Bold = true;
        titleCell.Style.Font.FontSize = 14;
        titleCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        titleCell.Style.Font.FontColor = XLColor.FromHtml("#1a2332");

        ws.Cell(2, 1).Value = $"Từ ngày {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 6 + dateRange.Count).Merge();
        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(2, 1).Style.Font.Italic = true;
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;

        // ---- Column headers row ----
        var headerRow = 4;
        var colHeaders = new[] { "#", "Mã NV", "Họ và tên", "Phòng ban", "Chức vụ", "Tổng công" };
        for (int i = 0; i < colHeaders.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = colHeaders[i];
            StyleHeader(cell);
        }
        // Date columns
        for (int d = 0; d < dateRange.Count; d++)
        {
            var date = dateRange[d];
            var cell = ws.Cell(headerRow, 7 + d);
            cell.Value = date.ToString("dd/MM");
            StyleHeader(cell);
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
        }

        // ---- Data rows ----
        int row = headerRow + 1;
        int idx = 1;
        decimal grandTotal = 0;

        foreach (var user in users)
        {
            var userRecords = groupedByUser.GetValueOrDefault(user.Id) ?? new();
            var userExtra = extraByUser.GetValueOrDefault(user.Id) ?? new();
            var pbName = user.UserPhongBans.FirstOrDefault(up => up.IsActive)?.PhongBan?.Ten ?? "-";

            // Summary columns
            decimal totalCong = userRecords.Sum(r => r.SoCong);
            decimal extraHours = userExtra.Sum(r => r.TongGioLam);
            grandTotal += totalCong;

            ws.Cell(row, 1).Value = idx;
            ws.Cell(row, 2).Value = user.Ma ?? "-";
            ws.Cell(row, 3).Value = user.FullName;
            ws.Cell(row, 4).Value = pbName;
            ws.Cell(row, 5).Value = user.ChucVu?.Ten ?? "-";
            ws.Cell(row, 6).Value = totalCong;

            // Attendance by date
            for (int d = 0; d < dateRange.Count; d++)
            {
                var date = dateRange[d];
                var dayRecord = userRecords.Where(r => r.NgayLamViec == date).ToList();
                var extra = userExtra.Where(r => r.NgayLamViec == date).ToList();

                var cell = ws.Cell(row, 7 + d);
                if (dayRecord.Any())
                {
                    var caCode = string.Join("/", dayRecord.Select(r => r.CaLamViec?.Ma ?? "?"));
                    var hasExtra = extra.Any();
                    cell.Value = caCode + (hasExtra ? "⚡" : "");
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
                    cell.Style.Font.FontColor = XLColor.FromHtml("#1E40AF");
                }
                else
                {
                    var isWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
                    if (isWeekend)
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
                }
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // Row styling
            StyleDataRow(ws, row, colHeaders.Length + dateRange.Count);
            if (idx % 2 == 0)
                ws.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");

            row++;
            idx++;
        }

        // ---- Summary row ----
        var sumRow = row;
        ws.Cell(sumRow, 3).Value = "TỔNG CỘNG";
        ws.Cell(sumRow, 6).Value = grandTotal;
        ws.Range(sumRow, 1, sumRow, 6).Style.Font.Bold = true;
        ws.Range(sumRow, 1, sumRow, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#EFF6FF");
        ws.Range(sumRow, 1, sumRow, 6).Style.Font.FontColor = XLColor.FromHtml("#1a2332");

        // ---- Footnote ----
        ws.Cell(sumRow + 2, 1).Value = $"Xuất ngày: {DateTime.Now:dd/MM/yyyy HH:mm}   |   ⚡ = Có công đột xuất";
        ws.Cell(sumRow + 2, 1).Style.Font.Italic = true;
        ws.Cell(sumRow + 2, 1).Style.Font.FontColor = XLColor.Gray;

        // ---- Column widths ----
        ws.Column(1).Width = 5;
        ws.Column(2).Width = 10;
        ws.Column(3).Width = 25;
        ws.Column(4).Width = 22;
        ws.Column(5).Width = 18;
        ws.Column(6).Width = 10;
        for (int d = 0; d < dateRange.Count; d++)
            ws.Column(7 + d).Width = 8;

        // ---- Freeze panes & sheet settings ----
        ws.SheetView.FreezeRows(headerRow);
        ws.SheetView.FreezeColumns(6);

        // ---- Export ----
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        var kyName = congKy.Ten?.Replace("/", "-") ?? $"{startDate:yyyyMMdd}";
        var pbPart = string.IsNullOrEmpty(phongBanId) ? "TatCa" : phongBanId[..Math.Min(8, phongBanId.Length)];
        var fileName = $"ChamCong_{kyName}_{pbPart}_{DateTime.Now:MMddHHmm}.xlsx";

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    private static void StyleHeader(IXLCell cell)
    {
        cell.Style.Font.Bold = true;
        cell.Style.Font.FontSize = 10;
        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1a2332");
        cell.Style.Font.FontColor = XLColor.White;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#374151");
    }

    private static void StyleDataRow(IXLWorksheet ws, int row, int totalCols)
    {
        var range = ws.Range(row, 1, row, totalCols);
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Hair;
        range.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E5E7EB");
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(row).Height = 18;
    }
}
