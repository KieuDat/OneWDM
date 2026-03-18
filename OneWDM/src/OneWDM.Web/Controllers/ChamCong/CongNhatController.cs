using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.ChamCong;

[Authorize(Policy = "congnhat.view")]
public class CongNhatController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CongNhatController> _logger;

    public CongNhatController(ApplicationDbContext context, ILogger<CongNhatController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Trả về danh sách phòng ban mà user được phép xem chấm công.
    /// Ưu tiên: NhanSuChamCong > UserPhongBan > tất cả (admin).
    /// </summary>
    private async Task<List<string>> GetAllowedPhongBanIdsAsync(string userId)
    {
        var ccPbs = await _context.NhanSuChamCong
            .Where(nsc => nsc.UserId == userId)
            .Select(nsc => nsc.PhongBanId)
            .ToListAsync();
        if (ccPbs.Any()) return ccPbs.Distinct().ToList();

        var userPbs = await _context.UserPhongBan
            .Where(upb => upb.UserId == userId && upb.IsActive)
            .Select(upb => upb.PhongBanId)
            .ToListAsync();
        if (userPbs.Any()) return userPbs.Distinct().ToList();

        // Admin / không bị giới hạn
        return await _context.PhongBan
            .Where(p => p.IsActive)
            .Select(p => p.Id)
            .ToListAsync();
    }

    private async Task<List<CongKy>> GetAllAvailableCongKysAsync(List<string> userPhongBanIds)
    {
        IQueryable<CongKy> query = _context.CongKy
            .Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan);

        if (userPhongBanIds.Any())
            query = query.Where(c => c.PhongKys.Any(pk => userPhongBanIds.Contains(pk.PhongBanId)));

        return await query.OrderByDescending(c => c.TuNgay).ThenByDescending(c => c.DenNgay).ToListAsync();
    }

    public async Task<IActionResult> Index(
        string? congKyId, string? phongBanId,
        string? nguoiDuyetId, string? nguoiXemXetId,
        string searchTerm = "", int page = 1, int pageSize = 20)
    {
        var currentUserId = GetCurrentUserId();
        var userPhongBanIds = currentUserId != null
            ? await GetAllowedPhongBanIdsAsync(currentUserId)
            : new List<string>();

        var allCongKys = await GetAllAvailableCongKysAsync(userPhongBanIds);

        // ── Xác định công kỳ & date range ──
        DateOnly filterTuNgay, filterDenNgay;
        List<DateOnly> dateRange;
        CongKy? selectedCongKy = null;

        if (!string.IsNullOrEmpty(congKyId))
        {
            selectedCongKy = allCongKys.FirstOrDefault(c => c.Id == congKyId);
            if (selectedCongKy == null)
            {
                var pbs = userPhongBanIds.Any()
                    ? await _context.PhongBan.Where(p => p.IsActive && userPhongBanIds.Contains(p.Id)).OrderBy(p => p.Ten).ToListAsync()
                    : new List<PhongBan>();
                return View(new CongNhatListViewModel { CongKys = allCongKys, PhongBans = pbs, DateRange = new() });
            }
        }

        if (selectedCongKy == null && allCongKys.Any())
        {
            selectedCongKy = allCongKys.First();
            congKyId = selectedCongKy.Id;
        }

        if (selectedCongKy != null)
        {
            filterTuNgay = selectedCongKy.TuNgay;
            filterDenNgay = selectedCongKy.DenNgay;
        }
        else
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            filterTuNgay = new DateOnly(today.Year, today.Month, 1);
            filterDenNgay = filterTuNgay.AddMonths(1).AddDays(-1);
        }

        dateRange = new List<DateOnly>();
        for (var d = filterTuNgay; d <= filterDenNgay; d = d.AddDays(1)) dateRange.Add(d);

        // ── Validate phòng ban filter ──
        if (!string.IsNullOrEmpty(phongBanId))
        {
            if (!userPhongBanIds.Contains(phongBanId))
                return View(BuildEmptyVm(allCongKys, filterTuNgay, filterDenNgay, congKyId, phongBanId, dateRange));
            if (selectedCongKy != null && !selectedCongKy.PhongKys.Any(pk => pk.PhongBanId == phongBanId))
                return View(BuildEmptyVm(allCongKys, filterTuNgay, filterDenNgay, congKyId, phongBanId, dateRange));
        }

        // ── PhongBan IDs trong công kỳ (giao với quyền user) ──
        var congKyList = selectedCongKy != null ? new List<CongKy> { selectedCongKy } : new List<CongKy>();
        var phongBanIdsFromCongKy = congKyList
            .SelectMany(c => c.PhongKys.Select(pk => pk.PhongBanId)).Distinct().ToList();
        if (userPhongBanIds.Any())
            phongBanIdsFromCongKy = phongBanIdsFromCongKy.Where(id => userPhongBanIds.Contains(id)).ToList();

        // ── Build pair (User, PhongBan) với phân trang ──
        if (pageSize <= 0) pageSize = 20;
        if (pageSize > 100) pageSize = 100;
        if (page < 1) page = 1;

        var congKyIdsFilter = congKyList.Select(c => c.Id).ToList();

        var pairQuery = _context.User.Where(u => u.IsActive);

        // Filter tìm kiếm
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            pairQuery = pairQuery.Where(u =>
                (u.Ma != null && u.Ma.ToLower().Contains(st)) ||
                u.FullName.ToLower().Contains(st) ||
                (u.Email != null && u.Email.ToLower().Contains(st)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(st)));
        }

        // Filter quyền phòng ban
        if (!string.IsNullOrEmpty(phongBanId))
        {
            if (!userPhongBanIds.Contains(phongBanId))
                pairQuery = pairQuery.Where(u => false);
        }
        else if (userPhongBanIds.Any())
        {
            // sẽ filter dưới qua UserPhongBan
        }
        else
        {
            pairQuery = pairQuery.Where(u => false);
        }

        // Filter theo NhanSuPhongKy (chỉ lấy nhân sự được phân công theo công kỳ)
        if (congKyIdsFilter.Any())
        {
            if (!string.IsNullOrEmpty(phongBanId))
            {
                pairQuery = pairQuery.Where(u => _context.NhanSuPhongKy.Any(nspk =>
                    nspk.NhanSuId == u.Id &&
                    congKyIdsFilter.Contains(nspk.PhongKy!.CongKyId) &&
                    nspk.PhongKy.PhongBanId == phongBanId &&
                    nspk.NgayBatDau <= filterDenNgay &&
                    (nspk.NgayKetThuc == null || nspk.NgayKetThuc >= filterTuNgay)));
            }
            else
            {
                pairQuery = pairQuery.Where(u => _context.NhanSuPhongKy.Any(nspk =>
                    nspk.NhanSuId == u.Id &&
                    congKyIdsFilter.Contains(nspk.PhongKy!.CongKyId) &&
                    nspk.NgayBatDau <= filterDenNgay &&
                    (nspk.NgayKetThuc == null || nspk.NgayKetThuc >= filterTuNgay)));
            }
        }

        // Flatten (UserId, PhongBanId) — dựa trên NhanSuPhongKy để biết user thuộc PhongBan nào trong kỳ
        IQueryable<object> pairFlatten;
        if (congKyIdsFilter.Any())
        {
            // Lấy pair từ NhanSuPhongKy
            var nspkQuery = _context.NhanSuPhongKy
                .Include(nspk => nspk.PhongKy)
                .Where(nspk =>
                    congKyIdsFilter.Contains(nspk.PhongKy!.CongKyId) &&
                    nspk.NgayBatDau <= filterDenNgay &&
                    (nspk.NgayKetThuc == null || nspk.NgayKetThuc >= filterTuNgay) &&
                    (string.IsNullOrEmpty(phongBanId) || nspk.PhongKy.PhongBanId == phongBanId) &&
                    (!phongBanIdsFromCongKy.Any() || phongBanIdsFromCongKy.Contains(nspk.PhongKy.PhongBanId)));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var st = searchTerm.Trim().ToLower();
                nspkQuery = nspkQuery.Where(nspk =>
                    (nspk.NhanSu!.Ma != null && nspk.NhanSu.Ma.ToLower().Contains(st)) ||
                    nspk.NhanSu!.FullName.ToLower().Contains(st) ||
                    (nspk.NhanSu.Email != null && nspk.NhanSu.Email.ToLower().Contains(st)));
            }

            var nspkPairOrdered = nspkQuery
                .OrderBy(nspk => nspk.PhongKy!.PhongBan!.Ten ?? nspk.PhongKy.PhongBan.Ma ?? "")
                .ThenBy(nspk => nspk.NhanSu!.FullName)
                .ThenBy(nspk => nspk.NhanSuId)
                .Select(nspk => new { UserId = nspk.NhanSuId, PhongBanId = nspk.PhongKy!.PhongBanId });

            var totalPairs = await nspkPairOrdered.CountAsync();
            var totalPages = (int)Math.Ceiling(totalPairs / (double)pageSize);
            if (totalPages == 0) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var pairPage = await nspkPairOrdered.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var pageUserIds = pairPage.Select(p => p.UserId).Distinct().ToList();

            var users = await _context.User
                .Where(u => pageUserIds.Contains(u.Id))
                .Include(u => u.ChucVu)
                .Include(u => u.UserPhongBans.Where(upb => upb.IsActive)).ThenInclude(upb => upb.PhongBan)
                .ToListAsync();
            var userMap = users.ToDictionary(u => u.Id);

            // CongDotXuat map
            var congDotXuatList = await _context.CongDotXuat
                .Where(cdx => congKyIdsFilter.Contains(cdx.CongKyId) &&
                              dateRange.Contains(cdx.NgayLamViec) &&
                              pageUserIds.Contains(cdx.UserId))
                .ToListAsync();
            var congDotXuatMap = congDotXuatList
                .GroupBy(cdx => (cdx.CongKyId, cdx.NgayLamViec, cdx.UserId))
                .ToDictionary(g => g.Key, _ => true);

            // Build employee rows
            var employees = new List<CongNhatItemViewModel>();
            foreach (var pair in pairPage)
            {
                if (!userMap.TryGetValue(pair.UserId, out var user)) continue;
                var phongBan = await _context.PhongBan.FindAsync(pair.PhongBanId);
                if (phongBan == null) continue;

                var phongBanName = !string.IsNullOrEmpty(phongBan.Ma) ? $"{phongBan.Ma} - {phongBan.Ten}" : phongBan.Ten;

                var days = new Dictionary<DateOnly, List<CongNhatDayInfo>>();
                foreach (var date in dateRange)
                {
                    var dayRecords = new List<CongNhatDayInfo>();
                    foreach (var congKy in congKyList)
                    {
                        if (date < congKy.TuNgay || date > congKy.DenNgay) continue;
                        var congNhats = await _context.CongNhat
                            .Where(c => c.CongKyId == congKy.Id && c.UserId == user.Id &&
                                        c.NgayLamViec == date)
                            .Include(c => c.CaLamViec).ToListAsync();
                        foreach (var cn in congNhats)
                            dayRecords.Add(new CongNhatDayInfo
                            {
                                Id = cn.Id,
                                CaLamViecId = cn.CaLamViecId,
                                CaLamViecMa = cn.CaLamViec?.Ma ?? "",
                                CaLamViecTen = cn.CaLamViec?.Ten ?? "",
                                MauHienThi = cn.CaLamViec?.MauHienThi,
                                TrangThai = cn.TrangThai,
                                HasCongDotXuat = congDotXuatMap.ContainsKey((cn.CongKyId, cn.NgayLamViec, user.Id))
                            });
                    }
                    if (dayRecords.Any()) days[date] = dayRecords;
                }

                employees.Add(new CongNhatItemViewModel
                {
                    UserId = user.Id,
                    EmployeeCode = user.Ma ?? "",
                    FullName = user.FullName,
                    ChucDanh = user.ChucVu?.Ten ?? "",
                    PhongBanId = pair.PhongBanId,
                    PhongBanName = phongBanName,
                    Days = days
                });
            }

            var phongBans = userPhongBanIds.Any()
                ? await _context.PhongBan.Where(p => p.IsActive && userPhongBanIds.Contains(p.Id)).OrderBy(p => p.Ten).ToListAsync()
                : new List<PhongBan>();

            ViewData["Title"] = "Chấm công";
            ViewData["SearchTerm"] = searchTerm;

            return View(new CongNhatListViewModel
            {
                TuNgay = filterTuNgay, DenNgay = filterDenNgay,
                SelectedCongKyId = congKyId, PhongBanId = phongBanId,
                NguoiDuyetId = nguoiDuyetId, NguoiXemXetId = nguoiXemXetId,
                Employees = employees, PhongBans = phongBans,
                DateRange = dateRange, CongKys = allCongKys,
                PageNumber = page, PageSize = pageSize,
                TotalItems = totalPairs, TotalPages = totalPages
            });
        }

        // Không có công kỳ → trả về rỗng
        ViewData["Title"] = "Chấm công";
        ViewData["SearchTerm"] = searchTerm;
        var emptyPbs = userPhongBanIds.Any()
            ? await _context.PhongBan.Where(p => p.IsActive && userPhongBanIds.Contains(p.Id)).OrderBy(p => p.Ten).ToListAsync()
            : new List<PhongBan>();
        return View(new CongNhatListViewModel
        {
            TuNgay = filterTuNgay, DenNgay = filterDenNgay,
            SelectedCongKyId = congKyId, PhongBanId = phongBanId,
            DateRange = dateRange, CongKys = allCongKys, PhongBans = emptyPbs
        });
    }

    private CongNhatListViewModel BuildEmptyVm(
        List<CongKy> allCongKys, DateOnly tuNgay, DateOnly denNgay,
        string? congKyId, string? phongBanId, List<DateOnly> dateRange)
        => new()
        {
            TuNgay = tuNgay, DenNgay = denNgay,
            SelectedCongKyId = congKyId, PhongBanId = phongBanId,
            Employees = new(), PhongBans = new(), DateRange = dateRange, CongKys = allCongKys
        };

    [HttpGet]
    public async Task<IActionResult> GetDetail(string? id, string? userId = null, string? date = null, string? phongBanId = null)
    {
        CongNhatDetailViewModel viewModel;

        if (!string.IsNullOrEmpty(id))
        {
            var cn = await _context.CongNhat
                .Include(c => c.User).ThenInclude(u => u.UserPhongBans.Where(upb => upb.IsActive)).ThenInclude(upb => upb.PhongBan)
                .Include(c => c.CaLamViec).ThenInclude(c => c.ThoiGianTrongCa)
                .Include(c => c.CongKy)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (cn == null) return NotFound();

            var selectedPbId = !string.IsNullOrEmpty(phongBanId) ? phongBanId : cn.PhongBanId;
            var pbEntry = cn.User?.UserPhongBans?.FirstOrDefault(upb => upb.IsActive && upb.PhongBanId == selectedPbId);
            var pbName = pbEntry?.PhongBan != null ? $"{pbEntry.PhongBan.Ma} - {pbEntry.PhongBan.Ten}" : "";

            var thoiGian = cn.CaLamViec?.ThoiGianTrongCa
                .Select(t => new ThoiGianTrongCaInfo { Id = t.Id, GioBatDau = t.GioBatDau, GioKetThuc = t.GioKetThuc }).ToList() ?? new();

            var dotXuat = await _context.CongDotXuat
                .Where(x => x.CongKyId == cn.CongKyId && x.NgayLamViec == cn.NgayLamViec && x.UserId == cn.UserId)
                .Select(x => new CongDotXuatInfo
                {
                    Id = x.Id,
                    GioBatDau = x.GioBatDau.ToString("HH:mm"),
                    GioKetThuc = x.GioKetThuc.ToString("HH:mm"),
                    GhiChu = x.GhiChu
                })
                .ToListAsync();

            viewModel = new()
            {
                Id = cn.Id, CongKyId = cn.CongKyId, UserId = cn.UserId,
                UserName = cn.User?.FullName ?? "", PhongBanId = selectedPbId ?? "", PhongBanName = pbName,
                NgayLamViec = cn.NgayLamViec, CaLamViecId = cn.CaLamViecId,
                CaLamViecMa = cn.CaLamViec?.Ma ?? "", GhiChu = cn.GhiChu,
                ThoiGianTrongCa = thoiGian, CongDotXuat = dotXuat
            };
        }
        else if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(date))
        {
            if (!DateOnly.TryParse(date, out var ngayLamViec)) return BadRequest("Ngày không hợp lệ");

            var user = await _context.User
                .Include(u => u.UserPhongBans.Where(upb => upb.IsActive)).ThenInclude(upb => upb.PhongBan)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound();

            var pbName = "";
            if (!string.IsNullOrEmpty(phongBanId))
            {
                var upb = user.UserPhongBans?.FirstOrDefault(x => x.IsActive && x.PhongBanId == phongBanId);
                pbName = upb?.PhongBan != null ? $"{upb.PhongBan.Ma} - {upb.PhongBan.Ten}" : "";
            }

            // Tìm CongKyId từ NhanSuPhongKy
            string? congKyId = null;
            var nspkQuery = _context.NhanSuPhongKy
                .Include(x => x.PhongKy).ThenInclude(pk => pk.CongKy)
                .Where(x => x.NhanSuId == userId &&
                            x.PhongKy!.CongKy!.TuNgay <= ngayLamViec &&
                            x.PhongKy.CongKy.DenNgay >= ngayLamViec &&
                            x.NgayBatDau <= ngayLamViec &&
                            (x.NgayKetThuc == null || x.NgayKetThuc >= ngayLamViec));
            if (!string.IsNullOrEmpty(phongBanId))
                nspkQuery = nspkQuery.Where(x => x.PhongKy!.PhongBanId == phongBanId);
            var nspk = await nspkQuery.FirstOrDefaultAsync();
            if (nspk != null) congKyId = nspk.PhongKy?.CongKyId;

            viewModel = new()
            {
                Id = "", CongKyId = congKyId ?? "", UserId = userId,
                UserName = user.FullName, PhongBanId = phongBanId ?? "", PhongBanName = pbName,
                NgayLamViec = ngayLamViec, CaLamViecId = null, CaLamViecMa = "", GhiChu = null,
                ThoiGianTrongCa = new(), CongDotXuat = new()
            };
        }
        else return BadRequest("Id hoặc UserId và Date là bắt buộc");

        return PartialView("_UpdateModalPartial", viewModel);
    }

    /// <summary>
    /// Trả về JSON badge data để JS render client-side.
    /// Key chính: userId_CongNhat.PhongBanId_date → JS lookup theo userId_cell.phongBanId_date
    /// → chỉ cell có phongBanId đúng mới hiển thị badge.
    /// Fallback userId_date: chỉ dùng cho record cũ có PhongBanId sai (không thuộc NSPK nào).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCellBadges(
        string congKyId, string[] userIds, string tuNgay, string denNgay)
    {
        if (string.IsNullOrEmpty(congKyId) || userIds == null || !userIds.Any())
            return Json(new { });

        if (!DateOnly.TryParse(tuNgay, out var from) || !DateOnly.TryParse(denNgay, out var to))
            return Json(new { });

        var records = await _context.CongNhat
            .Where(c => c.CongKyId == congKyId
                        && userIds.Contains(c.UserId)
                        && c.NgayLamViec >= from && c.NgayLamViec <= to)
            .Include(c => c.CaLamViec)
            .ToListAsync();

        // Lấy tập hợp nspkPhongBanIds cho mỗi user (để detect dữ liệu cũ)
        var nspkPhongBanIds = await _context.NhanSuPhongKy
            .Include(x => x.PhongKy)
            .Where(x => userIds.Contains(x.NhanSuId)
                        && x.PhongKy!.CongKyId == congKyId
                        && x.NgayBatDau <= to
                        && (x.NgayKetThuc == null || x.NgayKetThuc >= from))
            .Select(x => new { x.NhanSuId, PbId = x.PhongKy!.PhongBanId })
            .ToListAsync();

        // Set: (userId, nspkPhongBanId) hợp lệ
        var validPairs = nspkPhongBanIds
            .Select(x => $"{x.NhanSuId}_{x.PbId}")
            .ToHashSet();

        // Map CongDotXuat
        var dotXuatSet = await _context.CongDotXuat
            .Where(x => x.CongKyId == congKyId && userIds.Contains(x.UserId)
                        && x.NgayLamViec >= from && x.NgayLamViec <= to)
            .Select(x => new { x.UserId, x.NgayLamViec })
            .ToListAsync();
        var dotXuatKeys = dotXuatSet
            .Select(x => $"{x.UserId}_{x.NgayLamViec:yyyy-MM-dd}").ToHashSet();

        var result = new Dictionary<string, object>();
        foreach (var rec in records)
        {
            var dateStr = rec.NgayLamViec.ToString("yyyy-MM-dd");
            var hasDx = dotXuatKeys.Contains($"{rec.UserId}_{dateStr}");
            var badge = new { id = rec.Id, ma = rec.CaLamViec?.Ma ?? "", mau = rec.CaLamViec?.MauHienThi ?? "", hasDX = hasDx };

            // Primary key: userId_cnPhongBanId_date
            var primaryKey = $"{rec.UserId}_{rec.PhongBanId}_{dateStr}";
            if (!result.ContainsKey(primaryKey))
                result[primaryKey] = new List<object> { badge };
            else
                ((List<object>)result[primaryKey]).Add(badge);

            // Fallback key userId_date: chỉ thêm nếu cnPhongBanId KHÔNG thuộc nspk hợp lệ (dữ liệu cũ)
            var pairKey = $"{rec.UserId}_{rec.PhongBanId}";
            if (!validPairs.Contains(pairKey))
            {
                var fallbackKey = $"{rec.UserId}_{dateStr}";
                if (!result.ContainsKey(fallbackKey))
                    result[fallbackKey] = new List<object> { badge };
                else
                    ((List<object>)result[fallbackKey]).Add(badge);
            }
        }

        return Json(result);
    }


    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "congnhat.create")]
    public async Task<IActionResult> QuickCheckIn([FromBody] QuickCheckInRequest request)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return Json(new { success = false, message = "Không thể xác định người dùng hiện tại" });
            if (request.UserPhongBanPairs?.Any() != true)
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một nhân viên" });
            if (string.IsNullOrEmpty(request.CaLamViecId))
                return Json(new { success = false, message = "Vui lòng chọn ca làm việc" });

            var caLamViec = await _context.CaLamViec.FindAsync(request.CaLamViecId);
            if (caLamViec == null)
                return Json(new { success = false, message = "Không tìm thấy ca làm việc" });

            var dateRange = new List<DateOnly>();
            for (var d = request.TuNgay; d <= request.DenNgay; d = d.AddDays(1)) dateRange.Add(d);

            int created = 0, updated = 0;
            foreach (var pair in request.UserPhongBanPairs)
            {
                // Tìm NhanSuPhongKy hợp lệ trong khoảng ngày
                NhanSuPhongKy? nspk = null;
                foreach (var date in dateRange)
                {
                    nspk = await _context.NhanSuPhongKy
                        .Include(x => x.PhongKy).ThenInclude(pk => pk.CongKy)
                        .Where(x => x.NhanSuId == pair.UserId &&
                                    x.PhongKy!.PhongBanId == pair.PhongBanId &&
                                    x.PhongKy.CongKy!.TuNgay <= date &&
                                    x.PhongKy.CongKy.DenNgay >= date &&
                                    x.NgayBatDau <= date &&
                                    (x.NgayKetThuc == null || x.NgayKetThuc >= date))
                        .FirstOrDefaultAsync();
                    if (nspk != null) break;
                }
                if (nspk == null) continue; // Bỏ qua nếu chưa phân công

                foreach (var date in dateRange)
                {
                    var congKy = nspk.PhongKy?.CongKy;
                    if (congKy == null || date < congKy.TuNgay || date > congKy.DenNgay) continue;

                    var existing = await _context.CongNhat.FirstOrDefaultAsync(c =>
                        c.CongKyId == congKy.Id && c.UserId == pair.UserId &&
                        c.PhongBanId == pair.PhongBanId && c.NgayLamViec == date);

                    if (existing != null)
                    {
                        if (existing.CaLamViecId == request.CaLamViecId) continue;
                        existing.CaLamViecId = request.CaLamViecId;
                        existing.CapNhatBoiId = currentUserId;
                        existing.CapNhatVao = DateTime.Now;
                        updated++;
                    }
                    else
                    {
                        _context.CongNhat.Add(new CongNhat
                        {
                            Id = Guid.NewGuid().ToString(),
                            CongKyId = congKy.Id,
                            UserId = pair.UserId,
                            PhongBanId = pair.PhongBanId,
                            NgayLamViec = date,
                            CaLamViecId = request.CaLamViecId,
                            SoCong = 1,
                            TrangThai = "Moi",
                            TaoBoiId = currentUserId,
                            CapNhatBoiId = currentUserId,
                            TaoVao = DateTime.Now,
                            CapNhatVao = DateTime.Now
                        });
                        created++;
                    }
                }
            }

            await _context.SaveChangesAsync();
            var msg = (created, updated) switch
            {
                (> 0, > 0) => $"Đã tạo {created} công mới, cập nhật {updated} công",
                (> 0, _) => $"Đã tạo {created} công mới",
                (_, > 0) => $"Đã cập nhật {updated} công",
                _ => "Không có dữ liệu nào được tạo. Kiểm tra nhân sự đã phân công vào công kỳ chưa."
            };
            var success = created > 0 || updated > 0;
            return Json(new { success, message = msg });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi chấm công nhanh");
            return Json(new { success = false, message = "Có lỗi xảy ra khi chấm công" });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] UpdateCongNhatRequest request)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return Json(new { success = false, message = "Không thể xác định người dùng hiện tại" });

            var authSvc = HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
            CongNhat? congNhat = null;

            if (!string.IsNullOrEmpty(request.Id))
                congNhat = await _context.CongNhat.Include(c => c.CongKy).FirstOrDefaultAsync(c => c.Id == request.Id);

            if (congNhat == null)
            {
                // ── Tạo mới ──
                var auth = await authSvc.AuthorizeAsync(User, "congnhat.create");
                if (!auth.Succeeded) return Json(new { success = false, message = "Bạn không có quyền tạo công nhật" });

                if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.Date))
                    return Json(new { success = false, message = "Cần cung cấp UserId và Date để tạo mới" });
                if (!DateOnly.TryParse(request.Date, out var ngayLamViec))
                    return Json(new { success = false, message = "Ngày không hợp lệ" });
                if (string.IsNullOrEmpty(request.CaLamViecId) && (request.CongDotXuat == null || !request.CongDotXuat.Any()))
                    return Json(new { success = false, message = "Phải chọn ca làm việc hoặc thêm công đột xuất" });

                var congKyId = request.CongKyId;
                var pbId = request.PhongBanId;

                // Tìm CongKyId từ NhanSuPhongKy nếu chưa có
                if (string.IsNullOrEmpty(congKyId))
                {
                    var nspkQ = _context.NhanSuPhongKy
                        .Include(x => x.PhongKy).ThenInclude(pk => pk.CongKy)
                        .Where(x => x.NhanSuId == request.UserId &&
                                    x.PhongKy!.CongKy!.TuNgay <= ngayLamViec &&
                                    x.PhongKy.CongKy.DenNgay >= ngayLamViec &&
                                    x.NgayBatDau <= ngayLamViec &&
                                    (x.NgayKetThuc == null || x.NgayKetThuc >= ngayLamViec));
                    if (!string.IsNullOrEmpty(pbId))
                        nspkQ = nspkQ.Where(x => x.PhongKy!.PhongBanId == pbId);
                    var nspk = await nspkQ.FirstOrDefaultAsync();
                    if (nspk == null)
                        return Json(new { success = false, message = $"Không tìm thấy kỳ chấm công cho ngày {ngayLamViec:dd/MM/yyyy}. Vui lòng phân công nhân sự vào kỳ trước." });
                    congKyId = nspk.PhongKy?.CongKyId ?? "";
                    if (string.IsNullOrEmpty(pbId)) pbId = nspk.PhongKy?.PhongBanId;
                }

                if (string.IsNullOrEmpty(pbId))
                    return Json(new { success = false, message = "Không thể xác định phòng ban. Vui lòng thử lại." });

                congNhat = new CongNhat
                {
                    Id = Guid.NewGuid().ToString(), CongKyId = congKyId, PhongBanId = pbId,
                    UserId = request.UserId, NgayLamViec = ngayLamViec,
                    CaLamViecId = string.IsNullOrEmpty(request.CaLamViecId) ? null : request.CaLamViecId,
                    SoCong = 1, TrangThai = "Moi", GhiChu = request.GhiChu,
                    TaoBoiId = currentUserId, CapNhatBoiId = currentUserId,
                    TaoVao = DateTime.Now, CapNhatVao = DateTime.Now
                };
                _context.CongNhat.Add(congNhat);
            }
            else
            {
                // ── Cập nhật ──
                var auth = await authSvc.AuthorizeAsync(User, "congnhat.edit");
                if (!auth.Succeeded) return Json(new { success = false, message = "Bạn không có quyền sửa công nhật" });
                if (string.IsNullOrEmpty(request.CaLamViecId) && (request.CongDotXuat == null || !request.CongDotXuat.Any()))
                    return Json(new { success = false, message = "Phải chọn ca làm việc hoặc thêm công đột xuất" });

                congNhat.CaLamViecId = string.IsNullOrEmpty(request.CaLamViecId) ? null : request.CaLamViecId;
                congNhat.GhiChu = request.GhiChu;
                // Fix PhongBanId nếu sai (chuyển sang phongBanId của cell đang click)
                if (!string.IsNullOrEmpty(request.PhongBanId))
                    congNhat.PhongBanId = request.PhongBanId;
                congNhat.CapNhatBoiId = currentUserId;
                congNhat.CapNhatVao = DateTime.Now;
            }


            await _context.SaveChangesAsync();

            // ── Xử lý CongDotXuat (GioBatDau/GioKetThuc là DateTime trong OneWDM) ──
            var validDotXuat = (request.CongDotXuat ?? new())
                .Where(cdx => !string.IsNullOrEmpty(cdx.GioBatDau) && !string.IsNullOrEmpty(cdx.GioKetThuc)
                           && TimeOnly.TryParse(cdx.GioBatDau, out var gb) && TimeOnly.TryParse(cdx.GioKetThuc, out var gk)
                           && gk > gb)
                .ToList();

            var existingIds = validDotXuat.Where(x => !string.IsNullOrEmpty(x.Id)).Select(x => x.Id!).ToList();
            var allExisting = await _context.CongDotXuat
                .Where(x => x.CongKyId == congNhat.CongKyId && x.NgayLamViec == congNhat.NgayLamViec && x.UserId == congNhat.UserId)
                .ToListAsync();

            var toDelete = allExisting.Where(x => !existingIds.Contains(x.Id)).ToList();
            if (toDelete.Any()) _context.CongDotXuat.RemoveRange(toDelete);

            var ngayDate = congNhat.NgayLamViec;
            foreach (var dx in validDotXuat)
            {
                if (!TimeOnly.TryParse(dx.GioBatDau, out var gbat) || !TimeOnly.TryParse(dx.GioKetThuc, out var gket)) continue;
                if (gket <= gbat) continue;

                // Ghép với ngày làm việc để tạo DateTime
                var gbatDt = ngayDate.ToDateTime(gbat);
                var gketDt = ngayDate.ToDateTime(gket);

                var existing = !string.IsNullOrEmpty(dx.Id) ? allExisting.FirstOrDefault(x => x.Id == dx.Id) : null;
                if (existing != null)
                {
                    existing.GioBatDau = gbatDt; existing.GioKetThuc = gketDt;
                    existing.GhiChu = dx.GhiChu; existing.CapNhatVao = DateTime.Now;
                }
                else
                {
                    _context.CongDotXuat.Add(new CongDotXuat
                    {
                        Id = Guid.NewGuid().ToString(),
                        CongKyId = congNhat.CongKyId, UserId = congNhat.UserId,
                        NgayLamViec = congNhat.NgayLamViec,
                        GioBatDau = gbatDt, GioKetThuc = gketDt,
                        GhiChu = dx.GhiChu, TaoVao = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã cập nhật chấm công thành công" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi cập nhật chấm công");
            return Json(new { success = false, message = $"Có lỗi xảy ra: {ex.Message}" });
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "congnhat.delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteCongNhatRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Id))
                return Json(new { success = false, message = "ID không hợp lệ" });

            var cn = await _context.CongNhat.FindAsync(request.Id);
            if (cn == null) return Json(new { success = false, message = "Không tìm thấy bản ghi" });

            var related = await _context.CongDotXuat
                .Where(x => x.CongKyId == cn.CongKyId && x.NgayLamViec == cn.NgayLamViec && x.UserId == cn.UserId)
                .ToListAsync();
            if (related.Any()) _context.CongDotXuat.RemoveRange(related);

            _context.CongNhat.Remove(cn);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã xóa công thành công" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi xóa công nhật");
            return Json(new { success = false, message = "Có lỗi xảy ra khi xóa" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCaLamViecList()
    {
        var list = await _context.CaLamViec
            .Where(c => c.IsActive)
            .OrderBy(c => c.Ma)
            .Select(c => new { id = c.Id, ma = c.Ma, ten = c.Ten, mauHienThi = c.MauHienThi })
            .ToListAsync();
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> GetPhongBansByCongKy(string? congKyId)
    {
        if (string.IsNullOrEmpty(congKyId)) return Json(new List<object>());
        var list = await _context.PhongKy
            .Where(pk => pk.CongKyId == congKyId)
            .Include(pk => pk.PhongBan)
            .Select(pk => new { id = pk.PhongBan!.Id, ma = pk.PhongBan.Ma, ten = pk.PhongBan.Ten })
            .ToListAsync();
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> GetThoiGianTrongCa(string caLamViecId)
    {
        if (string.IsNullOrEmpty(caLamViecId)) return Json(new List<object>());
        var list = await _context.ThoiGianTrongCa
            .Where(tg => tg.CaLamViecId == caLamViecId)
            .OrderBy(tg => tg.GioBatDau)
            .Select(tg => new { gioBatDau = tg.GioBatDau.ToString("HH:mm"), gioKetThuc = tg.GioKetThuc.ToString("HH:mm") })
            .ToListAsync();
        return Json(list);
    }
}
// ─── View Models ─────────────────────────────────────────────────────────────


public class CongNhatListViewModel
{
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public string? SelectedCongKyId { get; set; }
    public string? PhongBanId { get; set; }
    public string? NguoiDuyetId { get; set; }
    public string? NguoiXemXetId { get; set; }
    public List<CongNhatItemViewModel> Employees { get; set; } = new();
    public List<OneWDM.Domain.Entities.PhongBan> PhongBans { get; set; } = new();
    public List<DateOnly> DateRange { get; set; } = new();
    public List<OneWDM.Domain.Entities.CongKy> CongKys { get; set; } = new();
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

public class CongNhatItemViewModel
{
    public string UserId { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string ChucDanh { get; set; } = "";
    public string PhongBanId { get; set; } = "";
    public string PhongBanName { get; set; } = "";
    public Dictionary<DateOnly, List<CongNhatDayInfo>> Days { get; set; } = new();
}

public class CongNhatDayInfo
{
    public string Id { get; set; } = "";
    public string? CaLamViecId { get; set; }
    public string CaLamViecMa { get; set; } = "";
    public string CaLamViecTen { get; set; } = "";
    public string? MauHienThi { get; set; }
    public string TrangThai { get; set; } = "";
    public bool HasCongDotXuat { get; set; }
}

public class CongNhatDetailViewModel
{
    public string Id { get; set; } = "";
    public string CongKyId { get; set; } = "";
    public string UserId { get; set; } = "";
    public string UserName { get; set; } = "";
    public string PhongBanId { get; set; } = "";
    public string PhongBanName { get; set; } = "";
    public DateOnly NgayLamViec { get; set; }
    public string? CaLamViecId { get; set; }
    public string CaLamViecMa { get; set; } = "";
    public string? GhiChu { get; set; }
    public List<ThoiGianTrongCaInfo> ThoiGianTrongCa { get; set; } = new();
    public List<CongDotXuatInfo> CongDotXuat { get; set; } = new();
}

public class ThoiGianTrongCaInfo
{
    public string Id { get; set; } = "";
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }
}

public class CongDotXuatInfo
{
    public string Id { get; set; } = "";
    public string GioBatDau { get; set; } = "";
    public string GioKetThuc { get; set; } = "";
    public string? GhiChu { get; set; }
}

public class QuickCheckInRequest
{
    public List<UserPhongBanPair> UserPhongBanPairs { get; set; } = new();
    public string CaLamViecId { get; set; } = "";
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
}

public class UserPhongBanPair
{
    public string UserId { get; set; } = "";
    public string PhongBanId { get; set; } = "";
}

public class UpdateCongNhatRequest
{
    public string? Id { get; set; }
    public string UserId { get; set; } = "";
    public string Date { get; set; } = "";
    public string CongKyId { get; set; } = "";
    public string? PhongBanId { get; set; }
    public string? CaLamViecId { get; set; }
    public string? GhiChu { get; set; }
    public List<CongDotXuatInfo> CongDotXuat { get; set; } = new();
}

public class DeleteCongNhatRequest
{
    public string Id { get; set; } = "";
}
