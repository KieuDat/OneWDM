using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.ChamCong;

[Authorize(Policy = "calamviec.view")]
public class CaLamViecController : BaseController
{
    private readonly ApplicationDbContext _ctx;
    public CaLamViecController(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index(string? search)
    {
        var q = _ctx.CaLamViec
            .Include(c => c.ThoiGianTrongCa)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.Ma.Contains(search) || (c.Ten != null && c.Ten.Contains(search)));
        ViewData["Search"] = search;
        ViewData["Title"] = "Ca làm việc";
        return View(await q.OrderBy(c => c.Ma).ToListAsync());
    }

    [Authorize(Policy = "calamviec.create")]
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.IsEdit = false;
        return ModalOrView("_Form", new CaLamViec());
    }

    [Authorize(Policy = "calamviec.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CaLamViec model,
        [FromForm] string[] gioBatDau, [FromForm] string[] gioKetThuc)
    {
        if (!ModelState.IsValid)
            return IsAjaxRequest() ? JsonError("Dữ liệu không hợp lệ", GetModelStateErrors()) : ModalOrView("_Form", model);

        model.Id = Guid.NewGuid().ToString();
        model.TaoVao = DateTime.Now;
        _ctx.CaLamViec.Add(model);

        for (int i = 0; i < Math.Min(gioBatDau.Length, gioKetThuc.Length); i++)
        {
            if (TimeOnly.TryParse(gioBatDau[i], out var bd) && TimeOnly.TryParse(gioKetThuc[i], out var kt))
                _ctx.ThoiGianTrongCa.Add(new ThoiGianTrongCa { Id = Guid.NewGuid().ToString(), CaLamViecId = model.Id, GioBatDau = bd, GioKetThuc = kt, TaoVao = DateTime.Now });
        }

        await _ctx.SaveChangesAsync();
        return HandleAjaxResponse("Tạo ca làm việc thành công");
    }

    [Authorize(Policy = "calamviec.edit")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await _ctx.CaLamViec.Include(c => c.ThoiGianTrongCa).FirstOrDefaultAsync(c => c.Id == id);
        if (item == null) return NotFound();
        ViewBag.IsEdit = true;
        return ModalOrView("_Form", item);
    }

    [Authorize(Policy = "calamviec.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CaLamViec model,
        [FromForm] string[] gioBatDau, [FromForm] string[] gioKetThuc)
    {
        if (!ModelState.IsValid)
            return IsAjaxRequest() ? JsonError("Dữ liệu không hợp lệ", GetModelStateErrors()) : ModalOrView("_Form", model);

        var item = await _ctx.CaLamViec.Include(c => c.ThoiGianTrongCa).FirstOrDefaultAsync(c => c.Id == model.Id);
        if (item == null) return NotFound();

        item.Ma = model.Ma; item.Ten = model.Ten;
        item.MauHienThi = model.MauHienThi; item.GhiChu = model.GhiChu;
        item.IsActive = model.IsActive; item.CapNhatVao = DateTime.Now;
        _ctx.ThoiGianTrongCa.RemoveRange(item.ThoiGianTrongCa);
        for (int i = 0; i < Math.Min(gioBatDau.Length, gioKetThuc.Length); i++)
        {
            if (TimeOnly.TryParse(gioBatDau[i], out var bd) && TimeOnly.TryParse(gioKetThuc[i], out var kt))
                _ctx.ThoiGianTrongCa.Add(new ThoiGianTrongCa { Id = Guid.NewGuid().ToString(), CaLamViecId = item.Id, GioBatDau = bd, GioKetThuc = kt, TaoVao = DateTime.Now });
        }

        await _ctx.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật ca làm việc thành công");
    }

    [Authorize(Policy = "calamviec.delete")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _ctx.CaLamViec.Include(c => c.ThoiGianTrongCa).FirstOrDefaultAsync(c => c.Id == id);
        if (item == null) return NotFound();

        var inUse = await _ctx.CongNhat.AnyAsync(cn => cn.CaLamViecId == id);
        if (inUse) { TempData["Error"] = "Không thể xóa: ca đang được sử dụng trong chấm công."; return RedirectToAction(nameof(Index)); }

        _ctx.ThoiGianTrongCa.RemoveRange(item.ThoiGianTrongCa);
        _ctx.CaLamViec.Remove(item);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Xóa ca làm việc thành công";
        return RedirectToAction(nameof(Index));
    }
}

[Authorize(Policy = "congnam.view")]
public class DmNamController : BaseController
{
    private readonly ApplicationDbContext _ctx;
    public DmNamController(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index()
    {
        var nams = await _ctx.Nam.OrderByDescending(n => n.Nam).ToListAsync();
        ViewData["Title"] = "Quản lý năm";
        return View(nams);
    }

    [Authorize(Policy = "congnam.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoNam(int nam, string? ghiChu)
    {
        if (await _ctx.Nam.AnyAsync(n => n.Nam == nam))
            return JsonError($"Năm {nam} đã tồn tại");

        _ctx.Nam.Add(new DM_Nam
        {
            Id = Guid.NewGuid().ToString(),
            Nam = nam, GhiChu = ghiChu,
            IsActive = true, TaoVao = DateTime.Now
        });
        await _ctx.SaveChangesAsync();
        return JsonSuccess($"Đã tạo năm {nam}");
    }

    [Authorize(Policy = "congnam.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoNamHienTai()
    {
        var year = DateTime.Now.Year;
        if (!await _ctx.Nam.AnyAsync(n => n.Nam == year))
        {
            _ctx.Nam.Add(new DM_Nam
            {
                Id = Guid.NewGuid().ToString(),
                Nam = year, IsActive = true, TaoVao = DateTime.Now
            });
            await _ctx.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo năm {year}";
        }
        else
        {
            TempData["Info"] = $"Năm {year} đã tồn tại";
        }
        return RedirectToAction("Index", "CongNam");
    }

    [Authorize(Policy = "congnam.delete")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _ctx.Nam
            .Include(n => n.CongNams)
            .Include(n => n.CongKys)
            .FirstOrDefaultAsync(n => n.Id == id);
        if (item == null) return NotFound();
        if (item.CongNams.Any() || item.CongKys.Any())
        { TempData["Error"] = "Không thể xóa năm đã có dữ liệu công/kỳ."; return RedirectToAction(nameof(Index)); }

        _ctx.Nam.Remove(item);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa năm {item.Nam}";
        return RedirectToAction(nameof(Index));
    }
}

[Authorize(Policy = "congnam.view")]
public class CongNamController : BaseController
{
    private readonly ApplicationDbContext _ctx;
    public CongNamController(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index(string? namId, string? phongBanId, string? search)
    {
        var currentYear = DateTime.Now.Year;
        if (!await _ctx.Nam.AnyAsync(n => n.Nam == currentYear))
        {
            _ctx.Nam.Add(new DM_Nam
            {
                Id = Guid.NewGuid().ToString(),
                Nam = currentYear, IsActive = true, TaoVao = DateTime.Now
            });
            await _ctx.SaveChangesAsync();
        }

        var nams = await _ctx.Nam.OrderByDescending(n => n.Nam).ToListAsync();
        var phongBans = await _ctx.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();

        if (string.IsNullOrEmpty(namId))
            namId = nams.FirstOrDefault(n => n.Nam == currentYear)?.Id ?? nams.FirstOrDefault()?.Id;

        var q = _ctx.CongNam
            .Include(cn => cn.NhanVien).ThenInclude(u => u!.ChucVu)
            .Include(cn => cn.Nam)
            .Include(cn => cn.DonViChamCong)
            .AsQueryable();

        if (!string.IsNullOrEmpty(namId)) q = q.Where(cn => cn.NamId == namId);
        if (!string.IsNullOrEmpty(phongBanId)) q = q.Where(cn => cn.DonViChamCongId == phongBanId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(cn => cn.NhanVien!.FullName.Contains(search) || cn.NhanVien.Ma!.Contains(search));

        ViewBag.Nams = nams;
        ViewBag.PhongBans = phongBans;
        ViewBag.SelectedNamId = namId;
        ViewBag.SelectedPhongBanId = phongBanId;
        ViewData["Search"] = search;
        ViewData["Title"] = "Công năm";
        return View(await q.OrderBy(cn => cn.NhanVien!.FullName).ToListAsync());
    }

    [Authorize(Policy = "congnam.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreate(string namId, string phongBanId)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrEmpty(currentUserId))
        {
            TempData["Error"] = "Không xác định được người dùng hiện tại. Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(Index), new { namId, phongBanId });
        }

        var nam = await _ctx.Nam.FindAsync(namId);
        if (nam == null) return BadRequest("Năm không tồn tại");

        // Verify current user exists in DB (FK constraint)
        var currentUserExists = await _ctx.User.AnyAsync(u => u.Id == currentUserId);
        if (!currentUserExists)
        {
            TempData["Error"] = "Tài khoản của bạn không tồn tại trong hệ thống. Vui lòng liên hệ quản trị viên.";
            return RedirectToAction(nameof(Index), new { namId, phongBanId });
        }

        // Get ALL active users in department
        var userIds = await _ctx.UserPhongBan
            .Where(up => up.PhongBanId == phongBanId && up.IsActive)
            .Select(up => up.UserId).ToListAsync();

        if (!userIds.Any())
        {
            TempData["Warning"] = "Phòng ban không có nhân viên nào đang hoạt động.";
            return RedirectToAction(nameof(Index), new { namId, phongBanId });
        }

        // Check existing by (NamId, NhanVienId, DonViChamCongId) - user có thể thuộc nhiều phòng ban
        var existing = await _ctx.CongNam
            .Where(cn => cn.NamId == namId && cn.DonViChamCongId == phongBanId && userIds.Contains(cn.NhanVienId!))
            .Select(cn => cn.NhanVienId).ToListAsync();

        var toAdd = userIds.Except(existing!).ToList();
        foreach (var uid in toAdd)
        {
            _ctx.CongNam.Add(new CongNam
            {
                Id = Guid.NewGuid().ToString(),
                NamId = namId, NhanVienId = uid,
                DonViChamCongId = phongBanId,
                SoCong = 0, TrangThai = "ChuaChot",
                TaoBoiId = currentUserId, TaoVao = DateTime.Now
            });
        }

        try
        {
            await _ctx.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            var inner = ex.InnerException?.Message ?? ex.Message;
            TempData["Error"] = $"Lỗi khi lưu dữ liệu: {inner}";
            return RedirectToAction(nameof(Index), new { namId, phongBanId });
        }

        TempData["Success"] = toAdd.Count > 0
            ? $"Đã tạo {toAdd.Count} bản ghi công năm"
            : "Tất cả nhân viên đã có bản ghi công năm";
        return RedirectToAction(nameof(Index), new { namId, phongBanId });
    }

    [Authorize(Policy = "congnam.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreateAll(string namId)
    {
        // Create CongNam for ALL active users regardless of department
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrEmpty(currentUserId))
        {
            var errMsg = "Không xác định được người dùng hiện tại. Vui lòng đăng nhập lại.";
            return IsAjaxRequest() ? JsonError(errMsg) : BadRequest(errMsg);
        }

        var nam = await _ctx.Nam.FindAsync(namId);
        if (nam == null) return BadRequest("Năm không tồn tại");

        // Verify current user exists in DB (FK constraint)
        var currentUserExists = await _ctx.User.AnyAsync(u => u.Id == currentUserId);
        if (!currentUserExists)
        {
            var errMsg = "Tài khoản của bạn không tồn tại trong hệ thống. Vui lòng liên hệ quản trị viên.";
            return IsAjaxRequest() ? JsonError(errMsg) : BadRequest(errMsg);
        }

        var allUserIds = await _ctx.User.Where(u => u.IsActive).Select(u => u.Id).ToListAsync();

        // QuickCreateAll: 1 user chỉ có 1 record công năm (không phân biệt phòng ban)
        var existing = await _ctx.CongNam
            .Where(cn => cn.NamId == namId)
            .Select(cn => cn.NhanVienId).ToListAsync();

        var toAdd = allUserIds.Except(existing!).ToList();
        foreach (var uid in toAdd)
        {
            _ctx.CongNam.Add(new CongNam
            {
                Id = Guid.NewGuid().ToString(),
                NamId = namId, NhanVienId = uid,
                SoCong = 0, TrangThai = "ChuaChot",
                TaoBoiId = currentUserId, TaoVao = DateTime.Now
            });
        }

        try
        {
            await _ctx.SaveChangesAsync();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            var inner = ex.InnerException?.Message ?? ex.Message;
            if (IsAjaxRequest()) return JsonError($"Lỗi khi lưu dữ liệu: {inner}");
            TempData["Error"] = $"Lỗi khi lưu dữ liệu: {inner}";
            return RedirectToAction(nameof(Index), new { namId });
        }

        var msg = toAdd.Count > 0
            ? $"Đã tạo {toAdd.Count} bản ghi công năm cho toàn bộ nhân viên"
            : "Tất cả nhân viên đã có bản ghi công năm";
        if (IsAjaxRequest())
            return JsonSuccess(msg);
        TempData["Success"] = msg;
        return RedirectToAction(nameof(Index), new { namId });
    }

    [Authorize(Policy = "congnam.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSoCong(string id, decimal soCong, string? ghiChu)
    {
        var item = await _ctx.CongNam.FindAsync(id);
        if (item == null) return JsonError("Không tìm thấy bản ghi");
        item.SoCong = soCong; item.GhiChu = ghiChu; item.CapNhatVao = DateTime.Now;
        await _ctx.SaveChangesAsync();
        return JsonSuccess("Cập nhật thành công");
    }

    [Authorize(Policy = "congnam.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChuyenTrangThai(string id, string trangThai)
    {
        var item = await _ctx.CongNam.FindAsync(id);
        if (item == null) return JsonError("Không tìm thấy");
        item.TrangThai = trangThai;
        if (trangThai == "XemXet") { item.XemXetBoiId = GetCurrentUserId(); item.XemXetVao = DateTime.Now; }
        else if (trangThai == "DaDuyet") { item.DuyetBoiId = GetCurrentUserId(); item.DuyetVao = DateTime.Now; }
        item.CapNhatVao = DateTime.Now;
        await _ctx.SaveChangesAsync();
        return JsonSuccess($"Chuyển trạng thái thành {trangThai}");
    }

    [Authorize(Policy = "congnam.delete")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _ctx.CongNam.FindAsync(id);
        if (item == null) return NotFound();
        _ctx.CongNam.Remove(item);
        await _ctx.SaveChangesAsync();
        return JsonSuccess("Đã xóa bản ghi");
    }
}

// ============================================================
// CONG KY – Work period
// ============================================================
[Authorize(Policy = "congky.view")]
public class CongKyController : BaseController
{
    private readonly ApplicationDbContext _ctx;
    public CongKyController(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<IActionResult> Index(string? namId)
    {
        var nams = await _ctx.Nam.OrderByDescending(n => n.Nam).ToListAsync();
        if (string.IsNullOrEmpty(namId))
            namId = nams.FirstOrDefault(n => n.Nam == DateTime.Now.Year)?.Id ?? nams.FirstOrDefault()?.Id;

        var q = _ctx.CongKy
            .Include(ck => ck.Nam)
            .Include(ck => ck.PhongKys).ThenInclude(pk => pk.PhongBan)
            .Include(ck => ck.TaoBoi)
            .AsQueryable();
        if (!string.IsNullOrEmpty(namId)) q = q.Where(ck => ck.NamId == namId);

        ViewBag.Nams = nams;
        ViewBag.SelectedNamId = namId;
        ViewBag.PhongBans = await _ctx.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();
        ViewData["Title"] = "Công kỳ";
        return View(await q.OrderByDescending(ck => ck.TuNgay).ToListAsync());
    }

    [Authorize(Policy = "congky.create")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var nams = await _ctx.Nam.OrderByDescending(n => n.Nam).ToListAsync();
        ViewBag.Nams = nams;

        // Mặc định: tháng sau
        var today   = DateTime.Today;
        var nextMonth = new DateTime(today.Year, today.Month, 1).AddMonths(1);
        var lastDay   = new DateTime(nextMonth.Year, nextMonth.Month,
                            DateTime.DaysInMonth(nextMonth.Year, nextMonth.Month));

        var model = new CongKy
        {
            Ten     = $"Tháng {nextMonth.Month:D2}/{nextMonth.Year}",
            TuNgay  = DateOnly.FromDateTime(nextMonth),
            DenNgay = DateOnly.FromDateTime(lastDay),
            // SoCong sẽ được JS tính tự động, dùng giá trị backend làm fallback
            SoCong  = CountWeekdays(nextMonth, lastDay)
        };

        // Gán NamId mặc định theo năm của tháng sau
        var namOfNext = nams.FirstOrDefault(n => n.Nam == nextMonth.Year);
        if (namOfNext != null) model.NamId = namOfNext.Id;

        ViewBag.AllPhongBans = await _ctx.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();
        ViewBag.IsEdit = false;
        return ModalOrView("_Form", model);
    }

    private static decimal CountWeekdays(DateTime from, DateTime to)
    {
        int count = 0;
        for (var d = from; d <= to; d = d.AddDays(1))
            if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                count++;
        return count;
    }

    [Authorize(Policy = "congky.create")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CongKy model, [FromForm] string[] phongBanIds)
    {
        // TaoBoiId và Id được set trong controller, loại khỏi validation
        ModelState.Remove(nameof(CongKy.TaoBoiId));
        ModelState.Remove(nameof(CongKy.Id));

        if (!ModelState.IsValid)
            return IsAjaxRequest() ? JsonError("Dữ liệu không hợp lệ", GetModelStateErrors()) : ModalOrView("_Form", model);

        model.Id = Guid.NewGuid().ToString();
        model.TaoBoiId = GetCurrentUserId()!;
        model.TaoVao = DateTime.Now;
        model.TrangThai = "Mo";
        if (string.IsNullOrEmpty(model.Ten))
            model.Ten = $"{model.TuNgay:dd/MM} - {model.DenNgay:dd/MM/yyyy}";
        _ctx.CongKy.Add(model);
        await _ctx.SaveChangesAsync(); // lưu CongKy trước để có Id

        // Tạo PhongKy + seed NhanSuPhongKy từ UserPhongBan (giống OneStaff)
        foreach (var pbId in phongBanIds.Where(id => !string.IsNullOrEmpty(id)))
        {
            var phongKy = new PhongKy { Id = Guid.NewGuid().ToString(), CongKyId = model.Id, PhongBanId = pbId, TaoVao = DateTime.Now };
            _ctx.PhongKy.Add(phongKy);
            await _ctx.SaveChangesAsync(); // lưu PhongKy để có Id

            // Seed NhanSuPhongKy theo UserPhongBan đang hoạt động
            var nhanSuIds = await _ctx.UserPhongBan
                .Where(upb => upb.PhongBanId == pbId && upb.IsActive)
                .Join(_ctx.User, upb => upb.UserId, u => u.Id, (upb, u) => new { upb.UserId, u.IsActive })
                .Where(x => x.IsActive)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            foreach (var userId in nhanSuIds)
            {
                _ctx.NhanSuPhongKy.Add(new NhanSuPhongKy
                {
                    Id = Guid.NewGuid().ToString(),
                    PhongKyId = phongKy.Id,
                    NhanSuId = userId,
                    NgayBatDau = model.TuNgay,
                    NgayKetThuc = model.DenNgay,
                    TaoVao = DateTime.Now
                });
            }
        }

        await _ctx.SaveChangesAsync();
        return HandleAjaxResponse("Tạo công kỳ thành công");
    }

    [Authorize(Policy = "congky.edit")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await _ctx.CongKy.Include(ck => ck.PhongKys).FirstOrDefaultAsync(ck => ck.Id == id);
        if (item == null) return NotFound();
        ViewBag.Nams = await _ctx.Nam.OrderByDescending(n => n.Nam).ToListAsync();
        ViewBag.AllPhongBans = await _ctx.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();
        ViewBag.AssignedPhongBanIds = item.PhongKys.Select(pk => pk.PhongBanId).ToList();
        ViewBag.IsEdit = true;
        return ModalOrView("_Form", item);
    }

    [Authorize(Policy = "congky.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CongKy model, [FromForm] string[] phongBanIds)
    {
        // TaoBoiId không post từ form, loại khỏi validation
        ModelState.Remove(nameof(CongKy.TaoBoiId));

        if (!ModelState.IsValid)
            return IsAjaxRequest() ? JsonError("Dữ liệu không hợp lệ", GetModelStateErrors()) : ModalOrView("_Form", model);

        var item = await _ctx.CongKy.Include(ck => ck.PhongKys).FirstOrDefaultAsync(ck => ck.Id == model.Id);
        if (item == null) return NotFound();

        item.Ten = model.Ten; item.TuNgay = model.TuNgay; item.DenNgay = model.DenNgay;
        item.SoCong = model.SoCong; item.GhiChu = model.GhiChu; item.CapNhatVao = DateTime.Now;

        // Re-sync PhongKys (Cascade xóa NhanSuPhongKy theo PhongKy)
        _ctx.PhongKy.RemoveRange(item.PhongKys);
        await _ctx.SaveChangesAsync(); // lưu để xóa PhongKy cũ trước

        // Tạo lại PhongKy + seed NhanSuPhongKy từ UserPhongBan (giống OneStaff)
        foreach (var pbId in phongBanIds.Where(id => !string.IsNullOrEmpty(id)))
        {
            var phongKy = new PhongKy { Id = Guid.NewGuid().ToString(), CongKyId = item.Id, PhongBanId = pbId, TaoVao = DateTime.Now };
            _ctx.PhongKy.Add(phongKy);
            await _ctx.SaveChangesAsync(); // lưu PhongKy để có Id

            // Seed NhanSuPhongKy theo UserPhongBan đang hoạt động
            var nhanSuIds = await _ctx.UserPhongBan
                .Where(upb => upb.PhongBanId == pbId && upb.IsActive)
                .Join(_ctx.User, upb => upb.UserId, u => u.Id, (upb, u) => new { upb.UserId, u.IsActive })
                .Where(x => x.IsActive)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            foreach (var userId in nhanSuIds)
            {
                _ctx.NhanSuPhongKy.Add(new NhanSuPhongKy
                {
                    Id = Guid.NewGuid().ToString(),
                    PhongKyId = phongKy.Id,
                    NhanSuId = userId,
                    NgayBatDau = item.TuNgay,
                    NgayKetThuc = item.DenNgay,
                    TaoVao = DateTime.Now
                });
            }
        }

        await _ctx.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật công kỳ thành công");
    }

    [Authorize(Policy = "congky.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Dong(string id)
    {
        var item = await _ctx.CongKy.FindAsync(id);
        if (item == null) return NotFound();
        item.TrangThai = "Dong"; item.CapNhatVao = DateTime.Now;
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Đã đóng công kỳ";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "congky.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MoLai(string id)
    {
        var item = await _ctx.CongKy.FindAsync(id);
        if (item == null) return NotFound();
        item.TrangThai = "Mo"; item.CapNhatVao = DateTime.Now;
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Đã mở lại công kỳ";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "congky.delete")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _ctx.CongKy.Include(ck => ck.PhongKys).Include(ck => ck.CongNhat).FirstOrDefaultAsync(ck => ck.Id == id);
        if (item == null) return NotFound();
        if (item.CongNhat.Any())
        { TempData["Error"] = "Không thể xóa: công kỳ đã có dữ liệu chấm công."; return RedirectToAction(nameof(Index)); }

        _ctx.PhongKy.RemoveRange(item.PhongKys);
        _ctx.CongKy.Remove(item);
        await _ctx.SaveChangesAsync();
        TempData["Success"] = "Xóa công kỳ thành công";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-seed NhanSuPhongKy cho một công kỳ từ UserPhongBan (dùng cho công kỳ cũ chưa có nhân sự)</summary>
    [Authorize(Policy = "congky.edit")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReseedNhanSuPhongKy(string id)
    {
        var item = await _ctx.CongKy
            .Include(ck => ck.PhongKys).ThenInclude(pk => pk.NhanSuPhongKys)
            .FirstOrDefaultAsync(ck => ck.Id == id);
        if (item == null) return NotFound();

        int seeded = 0;
        foreach (var phongKy in item.PhongKys)
        {
            var existingUserIds = phongKy.NhanSuPhongKys.Select(n => n.NhanSuId).ToHashSet();

            var nhanSuIds = await _ctx.UserPhongBan
                .Where(upb => upb.PhongBanId == phongKy.PhongBanId && upb.IsActive)
                .Join(_ctx.User, upb => upb.UserId, u => u.Id, (upb, u) => new { upb.UserId, u.IsActive })
                .Where(x => x.IsActive)
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            foreach (var userId in nhanSuIds.Where(uid => !existingUserIds.Contains(uid)))
            {
                _ctx.NhanSuPhongKy.Add(new NhanSuPhongKy
                {
                    Id = Guid.NewGuid().ToString(),
                    PhongKyId = phongKy.Id,
                    NhanSuId = userId,
                    NgayBatDau = item.TuNgay,
                    NgayKetThuc = item.DenNgay,
                    TaoVao = DateTime.Now
                });
                seeded++;
            }
        }

        await _ctx.SaveChangesAsync();
        return HandleAjaxResponse($"Đã seed {seeded} nhân sự vào công kỳ ({item.PhongKys.Count} phòng kỳ)");
    }
}
