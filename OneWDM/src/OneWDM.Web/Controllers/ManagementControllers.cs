using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers;

[Authorize(Policy = "department.view")]
public class PhongBanController : BaseController
{
    private readonly ApplicationDbContext _context;
    public PhongBanController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string searchTerm = "")
    {
        var query = _context.PhongBan.Include(p => p.Parent).Include(p => p.UserPhongBans).AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            query = query.Where(p => p.Ma.ToLower().Contains(st) || p.Ten.ToLower().Contains(st) || (p.GhiChu != null && p.GhiChu.ToLower().Contains(st)));
        }
        var items = await query.OrderBy(p => p.Ma).ToListAsync();
        ViewData["SearchTerm"] = searchTerm;
        ViewData["Title"] = "Quản lý phòng ban";
        return View(items);
    }

    [Authorize(Policy = "department.manage")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Parents = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ma).ToListAsync();
        return ModalOrView("_PhongBanForm", new PhongBan());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "department.manage")]
    public async Task<IActionResult> Create(PhongBan model)
    {
        if (await _context.PhongBan.AnyAsync(p => p.Ma == model.Ma))
            ModelState.AddModelError("Ma", "Mã phòng ban đã tồn tại");

        if (!ModelState.IsValid)
        {
            if (IsAjaxRequest()) return JsonError("Vui lòng kiểm tra lại", GetModelStateErrors());
            ViewBag.Parents = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ma).ToListAsync();
            return View(model);
        }

        model.Id = Guid.NewGuid().ToString(); model.TaoVao = DateTime.Now;
        _context.PhongBan.Add(model);
        await _context.SaveChangesAsync();
        return HandleAjaxResponse("Thêm phòng ban thành công!");
    }

    [Authorize(Policy = "department.manage")]
    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();
        var item = await _context.PhongBan.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Parents = await _context.PhongBan.Where(p => p.IsActive && p.Id != id).OrderBy(p => p.Ma).ToListAsync();
        return ModalOrView("_PhongBanForm", item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "department.manage")]
    public async Task<IActionResult> Edit(string id, PhongBan model)
    {
        if (id != model.Id) return NotFound();
        if (await _context.PhongBan.AnyAsync(p => p.Ma == model.Ma && p.Id != id))
            ModelState.AddModelError("Ma", "Mã đã tồn tại");

        if (!ModelState.IsValid)
        {
            if (IsAjaxRequest()) return JsonError("Vui lòng kiểm tra lại", GetModelStateErrors());
            return View(model);
        }

        var item = await _context.PhongBan.FindAsync(id);
        if (item == null) return NotFound();
        item.Ma = model.Ma; item.Ten = model.Ten; item.GhiChu = model.GhiChu;
        item.ParentId = model.ParentId; item.IsActive = model.IsActive; item.CapNhatVao = DateTime.Now;
        await _context.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật phòng ban thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "department.manage")]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _context.PhongBan.FindAsync(id);
        if (item != null) { _context.PhongBan.Remove(item); await _context.SaveChangesAsync(); }
        if (IsAjaxRequest()) return JsonSuccess("Xóa thành công!");
        TempData["Success"] = "Xóa phòng ban thành công!";
        return RedirectToAction(nameof(Index));
    }
}

public class ChucVuController : BaseController
{
    private readonly ApplicationDbContext _context;
    public ChucVuController(ApplicationDbContext context) => _context = context;

    [Authorize(Policy = "position.view")]
    public async Task<IActionResult> Index(string searchTerm = "")
    {
        var query = _context.ChucVu.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            query = query.Where(c => c.Ma.ToLower().Contains(st) || c.Ten.ToLower().Contains(st));
        }
        var items = await query.OrderBy(c => c.Ma).ToListAsync();
        ViewData["SearchTerm"] = searchTerm; ViewData["Title"] = "Chức vụ";
        return View(items);
    }

    [Authorize(Policy = "position.manage")]
    public IActionResult Create() => ModalOrView("_ChucVuForm", new ChucVu());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "position.manage")]
    public async Task<IActionResult> Create(ChucVu model)
    {
        if (!ModelState.IsValid) { if (IsAjaxRequest()) return JsonError("Lỗi", GetModelStateErrors()); return View(model); }
        model.Id = Guid.NewGuid().ToString(); model.TaoVao = DateTime.Now;
        _context.ChucVu.Add(model); await _context.SaveChangesAsync();
        return HandleAjaxResponse("Thêm chức vụ thành công!");
    }

    [Authorize(Policy = "position.manage")]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await _context.ChucVu.FindAsync(id);
        if (item == null) return NotFound();
        return ModalOrView("_ChucVuForm", item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "position.manage")]
    public async Task<IActionResult> Edit(string id, ChucVu model)
    {
        if (id != model.Id) return NotFound();
        var item = await _context.ChucVu.FindAsync(id);
        if (item == null) return NotFound();
        item.Ma = model.Ma; item.Ten = model.Ten; item.GhiChu = model.GhiChu; item.IsActive = model.IsActive; item.CapNhatVao = DateTime.Now;
        await _context.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "position.manage")]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _context.ChucVu.FindAsync(id);
        if (item != null) { _context.ChucVu.Remove(item); await _context.SaveChangesAsync(); }
        if (IsAjaxRequest()) return JsonSuccess("Xóa thành công!");
        TempData["Success"] = "Xóa thành công!"; return RedirectToAction(nameof(Index));
    }
}

public class RoleController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly Application.Interfaces.IPermissionService _permissionService;
    public RoleController(ApplicationDbContext context, Application.Interfaces.IPermissionService permissionService)
    {
        _context = context; _permissionService = permissionService;
    }

    [Authorize(Policy = "role.view")]
    public async Task<IActionResult> Index()
    {
        var roles = await _context.Role.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).Include(r => r.UserRoles).OrderBy(r => r.Name).ToListAsync();
        ViewData["Title"] = "Vai trò";
        return View(roles);
    }

    [Authorize(Policy = "role.create")]
    public IActionResult Create() => ModalOrView("_RoleForm", new Role());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "role.create")]
    public async Task<IActionResult> Create(Role model)
    {
        if (!ModelState.IsValid) { if (IsAjaxRequest()) return JsonError("Lỗi", GetModelStateErrors()); return View(model); }
        model.Id = Guid.NewGuid().ToString(); model.TaoVao = DateTime.Now;
        _context.Role.Add(model); await _context.SaveChangesAsync();
        return HandleAjaxResponse("Thêm vai trò thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "permission.manage")]
    public async Task<IActionResult> SavePermissions(string roleId, List<string>? permissionIds)
    {
        var result = await _permissionService.AssignToRoleAsync(roleId, permissionIds ?? new());
        if (!result.IsSuccess) return JsonError(result.Error ?? "Lỗi");
        return JsonSuccess("Lưu quyền thành công!");
    }

    [Authorize(Policy = "role.edit")]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await _context.Role.FindAsync(id);
        if (item == null) return NotFound();
        return ModalOrView("_RoleForm", item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "role.edit")]
    public async Task<IActionResult> Edit(string id, Role model)
    {
        if (id != model.Id) return NotFound();
        var item = await _context.Role.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = model.Name; item.Description = model.Description; item.IsActive = model.IsActive; item.CapNhatVao = DateTime.Now;
        await _context.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật vai trò thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "role.delete")]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _context.Role.FindAsync(id);
        if (item != null) { _context.Role.Remove(item); await _context.SaveChangesAsync(); }
        if (IsAjaxRequest()) return JsonSuccess("Xóa thành công!");
        TempData["Success"] = "Xóa thành công!"; return RedirectToAction(nameof(Index));
    }
}

public class PermissionController : BaseController
{
    private readonly Application.Interfaces.IPermissionService _permissionService;
    public PermissionController(Application.Interfaces.IPermissionService permissionService) => _permissionService = permissionService;

    [Authorize(Policy = "permission.manage")]
    public async Task<IActionResult> Index()
    {
        var perms = await _permissionService.GetAllAsync();
        ViewData["Title"] = "Quản lý quyền hạn";
        return View(perms);
    }
}

public class VaiTroChamCongController : BaseController
{
    private readonly ApplicationDbContext _context;
    public VaiTroChamCongController(ApplicationDbContext context) => _context = context;

    [Authorize(Policy = "user.view")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string searchTerm = "")
    {
        var query = _context.User.Where(u => u.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            query = query.Where(u =>
                (u.Ma != null && u.Ma.ToLower().Contains(st)) ||
                u.FullName.ToLower().Contains(st) ||
                (u.Username != null && u.Username.ToLower().Contains(st)) ||
                (u.Email != null && u.Email.ToLower().Contains(st)));
        }

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var users = await query
            .OrderBy(u => u.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new { u.Id, u.Ma, u.FullName, u.Username })
            .ToListAsync();

        ViewBag.Users = users;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalRecords = total;
        ViewBag.PageSize = pageSize;
        ViewBag.SearchTerm = searchTerm;
        ViewData["Title"] = "Vai trò chấm công";
        return View();
    }

    [HttpGet, Authorize(Policy = "user.view")]
    public async Task<IActionResult> GetPhongBanByUser(string userId)
    {
        if (string.IsNullOrEmpty(userId)) return JsonError("Thiếu userId");

        var phongBans = await _context.PhongBan
            .Where(p => p.IsActive)
            .OrderBy(p => p.Ten)
            .Select(p => new { id = p.Id, ma = p.Ma, ten = p.Ten })
            .ToListAsync();

        var selectedIds = await _context.NhanSuChamCong
            .Where(n => n.UserId == userId)
            .Select(n => n.PhongBanId)
            .ToListAsync();

        var congTacIds = await _context.UserPhongBan
            .Where(upb => upb.UserId == userId && upb.IsActive)
            .Select(upb => upb.PhongBanId)
            .ToListAsync();

        var userPhongban = await _context.UserPhongBan
            .Where(upb => upb.UserId == userId && upb.IsActive)
            .Join(_context.PhongBan, upb => upb.PhongBanId, pb => pb.Id,
                  (upb, pb) => new { ma = pb.Ma, ten = pb.Ten })
            .OrderBy(x => x.ten)
            .ToListAsync();

        var result = phongBans.Select(p => new
        {
            p.id, p.ma, p.ten,
            isSelected = selectedIds.Contains(p.id),
            isPhongBanCongTac = congTacIds.Contains(p.id)
        });

        return Json(new { phongBans = result, userPhongban });
    }

    [HttpPost, IgnoreAntiforgeryToken, Authorize(Policy = "user.edit")]
    public async Task<IActionResult> TogglePhongBanChamCong([FromBody] ToggleChamCongRequest request)
    {
        if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.PhongBanId))
            return JsonError("Thiếu dữ liệu");

        var existing = await _context.NhanSuChamCong
            .FirstOrDefaultAsync(x => x.UserId == request.UserId && x.PhongBanId == request.PhongBanId);

        if (request.IsSelected)
        {
            if (existing == null)
            {
                _context.NhanSuChamCong.Add(new NhanSuChamCong
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = request.UserId,
                    PhongBanId = request.PhongBanId,
                    TaoVao = DateTime.Now
                });
            }
        }
        else
        {
            if (existing != null) _context.NhanSuChamCong.Remove(existing);
        }

        await _context.SaveChangesAsync();
        return JsonSuccess("Cập nhật thành công");
    }

    // Legacy: assign single
    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "user.edit")]
    public async Task<IActionResult> Assign([FromBody] AssignChamCongRequest request)
    {
        var existing = await _context.NhanSuChamCong
            .FirstOrDefaultAsync(n => n.UserId == request.UserId && n.PhongBanId == request.PhongBanId);
        if (existing == null)
        {
            _context.NhanSuChamCong.Add(new NhanSuChamCong
            {
                Id = Guid.NewGuid().ToString(), UserId = request.UserId,
                PhongBanId = request.PhongBanId, TaoVao = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }
        return JsonSuccess("Phân quyền thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "user.edit")]
    public async Task<IActionResult> Remove(string id)
    {
        var item = await _context.NhanSuChamCong.FindAsync(id);
        if (item != null) { _context.NhanSuChamCong.Remove(item); await _context.SaveChangesAsync(); }
        return JsonSuccess("Xóa thành công!");
    }
}

public class AssignChamCongRequest { public string UserId { get; set; } = ""; public string PhongBanId { get; set; } = ""; }
public class ToggleChamCongRequest  { public string UserId { get; set; } = ""; public string PhongBanId { get; set; } = ""; public bool IsSelected { get; set; } }
