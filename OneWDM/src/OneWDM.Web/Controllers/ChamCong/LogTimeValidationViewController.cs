using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.ChamCong;

[Authorize]
public class LogTimeValidationController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LogTimeValidationController> _logger;

    public LogTimeValidationController(ApplicationDbContext context, ILogger<LogTimeValidationController> logger)
    {
        _context = context;
        _logger  = logger;
    }

    // GET /LogTimeValidation
    public async Task<IActionResult> Index(
        string?   phongBanId   = null,
        string?   userId       = null,
        string?   from         = null,
        string?   to           = null,
        byte?     result       = null,
        string?   functionwpid = null,
        int       page         = 1,
        int       pageSize     = 20)
    {
        pageSize = Math.Clamp(pageSize, 10, 100);
        page     = Math.Max(page, 1);

        // Mặc định lọc ngày hôm nay nếu không có tham số from/to
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (string.IsNullOrWhiteSpace(from) && string.IsNullOrWhiteSpace(to))
        {
            from = today.ToString("yyyy-MM-dd");
            to   = today.ToString("yyyy-MM-dd");
        }

        DateOnly? fromDate = DateOnly.TryParse(from, out var fd) ? fd : null;
        DateOnly? toDate   = DateOnly.TryParse(to,   out var td) ? td : null;

        var query = _context.Log_TimeValidatetion
            .AsNoTracking()
            .Include(l => l.User).ThenInclude(u => u!.UserPhongBans.Where(upb => upb.IsActive))
                .ThenInclude(upb => upb.PhongBan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(userId))       query = query.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(phongBanId))   query = query.Where(l =>
            _context.UserPhongBan.Any(upb => upb.UserId == l.UserId && upb.PhongBanId == phongBanId && upb.IsActive));
        if (!string.IsNullOrWhiteSpace(functionwpid)) query = query.Where(l => l.FunctionWPID.Contains(functionwpid));
        if (result.HasValue)                          query = query.Where(l => l.Result == result.Value);
        if (fromDate.HasValue)
            query = query.Where(l => DateOnly.FromDateTime(l.CreateDate) >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(l => DateOnly.FromDateTime(l.CreateDate) <= toDate.Value);

        var total      = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        if (page > totalPages && totalPages > 0) page = totalPages;

        var items = await query
            .OrderByDescending(l => l.CreateDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Summary counts (không phân trang)
        var summaryQ = _context.Log_TimeValidatetion.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(userId))       summaryQ = summaryQ.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(phongBanId))   summaryQ = summaryQ.Where(l =>
            _context.UserPhongBan.Any(upb => upb.UserId == l.UserId && upb.PhongBanId == phongBanId && upb.IsActive));
        if (!string.IsNullOrWhiteSpace(functionwpid)) summaryQ = summaryQ.Where(l => l.FunctionWPID.Contains(functionwpid));
        if (fromDate.HasValue) summaryQ = summaryQ.Where(l => DateOnly.FromDateTime(l.CreateDate) >= fromDate.Value);
        if (toDate.HasValue)   summaryQ = summaryQ.Where(l => DateOnly.FromDateTime(l.CreateDate) <= toDate.Value);

        var totalAll    = await summaryQ.CountAsync();
        var viphamCount = await summaryQ.CountAsync(l => l.Result == 1);

        // Dropdowns
        var phongBans = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();
        var users     = await _context.User.Where(u => u.IsActive).OrderBy(u => u.FullName)
                            .Select(u => new { u.Id, u.FullName, u.Ma }).ToListAsync();

        ViewData["Title"]        = "Log cảnh báo vi phạm";
        ViewBag.PhongBans        = phongBans;
        ViewBag.Users            = users;
        ViewBag.SelectedPhongBan = phongBanId;
        ViewBag.SelectedUser     = userId;
        ViewBag.SelectedResult   = result;
        ViewBag.From             = from;
        ViewBag.To               = to;
        ViewBag.FunctionWPID     = functionwpid;
        ViewBag.Page             = page;
        ViewBag.PageSize         = pageSize;
        ViewBag.Total            = total;
        ViewBag.TotalPages       = totalPages;
        ViewBag.TotalAll         = totalAll;
        ViewBag.ViphamCount      = viphamCount;
        ViewBag.KhongVipham      = totalAll - viphamCount;

        return View(items);
    }

    // GET /LogTimeValidation/GetData — AJAX reload bảng
    [HttpGet]
    public async Task<IActionResult> GetData(
        string?   phongBanId   = null,
        string?   userId       = null,
        string?   from         = null,
        string?   to           = null,
        byte?     result       = null,
        string?   functionwpid = null,
        int       page         = 1,
        int       pageSize     = 20)
    {
        pageSize = Math.Clamp(pageSize, 10, 100);
        page     = Math.Max(page, 1);

        DateOnly? fromDate = DateOnly.TryParse(from, out var fd) ? fd : null;
        DateOnly? toDate   = DateOnly.TryParse(to,   out var td) ? td : null;

        var query = _context.Log_TimeValidatetion
            .AsNoTracking()
            .Include(l => l.User).ThenInclude(u => u!.UserPhongBans.Where(upb => upb.IsActive))
                .ThenInclude(upb => upb.PhongBan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(userId))       query = query.Where(l => l.UserId == userId);
        if (!string.IsNullOrWhiteSpace(phongBanId))   query = query.Where(l =>
            _context.UserPhongBan.Any(upb => upb.UserId == l.UserId && upb.PhongBanId == phongBanId && upb.IsActive));
        if (!string.IsNullOrWhiteSpace(functionwpid)) query = query.Where(l => l.FunctionWPID.Contains(functionwpid));
        if (result.HasValue)                          query = query.Where(l => l.Result == result.Value);
        if (fromDate.HasValue) query = query.Where(l => DateOnly.FromDateTime(l.CreateDate) >= fromDate.Value);
        if (toDate.HasValue)   query = query.Where(l => DateOnly.FromDateTime(l.CreateDate) <= toDate.Value);

        var total      = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        var items = await query
            .OrderByDescending(l => l.CreateDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.Id,
                l.UserId,
                UserFullName = l.User != null ? l.User.FullName : l.UserId,
                UserMa       = l.User != null ? l.User.Ma : null,
                PhongBanTen  = l.PhongBan != null ? l.PhongBan.Ten : null,
                PhongBanMa   = l.PhongBan != null ? l.PhongBan.Ma  : null,
                l.FunctionWPID,
                l.CreateDate,
                l.Result,
                l.Reason,
                l.TimeWork
            })
            .ToListAsync();

        return Json(new { success = true, total, totalPages, page, items });
    }
}
