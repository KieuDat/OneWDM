using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;
using OneWDM.Application.Interfaces;

namespace OneWDM.Web.Controllers;

[Authorize(Policy = "user.view")]
public class UserController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IAuthService _authService;
    private readonly IRoleService _roleService;
    private readonly ILogger<UserController> _logger;

    public UserController(ApplicationDbContext context, IAuthService authService, IRoleService roleService, ILogger<UserController> logger)
    {
        _context = context;
        _authService = authService;
        _roleService = roleService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string searchTerm = "")
    {
        var query = _context.User.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).Include(u => u.ChucVu).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var st = searchTerm.Trim().ToLower();
            query = query.Where(u =>
                (u.Ma != null && u.Ma.ToLower().Contains(st)) ||
                (u.Username.ToLower().Contains(st)) ||
                (u.FullName.ToLower().Contains(st)) ||
                (u.Email != null && u.Email.ToLower().Contains(st)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(st)));
        }

        var users = await query.OrderByDescending(u => u.TaoVao).ToListAsync();
        var userIds = users.Select(u => u.Id).ToList();
        var userPhongBans = await _context.UserPhongBan.Where(upb => userIds.Contains(upb.UserId) && upb.IsActive).Include(upb => upb.PhongBan).ToListAsync();
        var phongBanByUser = userPhongBans.Where(upb => upb.PhongBan?.IsActive == true).GroupBy(upb => upb.UserId).ToDictionary(g => g.Key, g => g.Select(x => x.PhongBan).Where(pb => pb != null).ToList());

        ViewBag.PhongBanByUser = phongBanByUser;
        ViewData["SearchTerm"] = searchTerm;
        ViewData["Title"] = "Quản lý người dùng";
        return View(users);
    }

    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();
        var user = await _context.User.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).Include(u => u.ChucVu).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        if (IsModalRequest()) return PartialView("_UserDetailsModal", user);
        return View(user);
    }

    [Authorize(Policy = "user.create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = await _roleService.GetAllAsync();
        ViewBag.ChucVus = await _context.ChucVu.Where(c => c.IsActive).OrderBy(c => c.Ma).ToListAsync();
        ViewBag.PhongBans = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ma).ToListAsync();
        if (IsModalRequest()) return PartialView("_UserForm");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "user.create")]
    public async Task<IActionResult> Create(User model, List<string>? selectedRoles, List<string>? selectedPhongBans, string? password)
    {
        if (await _context.User.AnyAsync(u => u.Username == model.Username))
            ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
        if (!string.IsNullOrEmpty(model.Email) && await _context.User.AnyAsync(u => u.Email == model.Email))
            ModelState.AddModelError("Email", "Email đã tồn tại");

        if (!ModelState.IsValid)
        {
            if (IsAjaxRequest()) return JsonError("Vui lòng kiểm tra lại thông tin", GetModelStateErrors());
            return await PrepareCreateView(model);
        }

        model.Id = Guid.NewGuid().ToString();
        model.PasswordHash = _authService.HashPassword(password ?? "123456");
        model.TaoVao = DateTime.Now;
        _context.User.Add(model);
        await _context.SaveChangesAsync();

        if (selectedRoles?.Any() == true)
            foreach (var roleId in selectedRoles)
                await _roleService.AssignToUserAsync(model.Id, roleId);

        if (selectedPhongBans?.Any() == true)
            foreach (var pbId in selectedPhongBans)
                _context.UserPhongBan.Add(new UserPhongBan { Id = Guid.NewGuid().ToString(), UserId = model.Id, PhongBanId = pbId });

        await _context.SaveChangesAsync();

        if (IsAjaxRequest()) return JsonSuccess("Thêm người dùng thành công!");
        TempData["Success"] = "Thêm người dùng thành công!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "user.edit")]
    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();
        var user = await _context.User.Include(u => u.UserRoles).Include(u => u.ChucVu).Include(u => u.UserPhongBans.Where(upb => upb.IsActive)).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        await PrepareEditViewBag(id);
        ViewBag.SelectedRoles = user.UserRoles.Select(ur => ur.RoleId).ToList();
        ViewBag.SelectedPhongBans = user.UserPhongBans.Select(upb => upb.PhongBanId).ToList();
        return ModalOrView("_UserForm", user);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "user.edit")]
    public async Task<IActionResult> Edit(string id, User model, List<string>? selectedRoles, List<string>? selectedPhongBans, string? password)
    {
        if (id != model.Id) return NotFound();
        if (await _context.User.AnyAsync(u => u.Username == model.Username && u.Id != id))
            ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
        if (!string.IsNullOrEmpty(model.Email) && await _context.User.AnyAsync(u => u.Email == model.Email && u.Id != id))
            ModelState.AddModelError("Email", "Email đã tồn tại");

        if (!ModelState.IsValid)
        {
            if (IsAjaxRequest()) return JsonError("Vui lòng kiểm tra lại", GetModelStateErrors());
            await PrepareEditViewBag(id);
            return View(model);
        }

        var user = await _context.User.Include(u => u.UserRoles).Include(u => u.UserPhongBans).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        user.Username = model.Username; user.Email = model.Email; user.Ma = model.Ma;
        user.ChucVuId = model.ChucVuId; user.FullName = model.FullName;
        user.PhoneNumber = model.PhoneNumber; user.Address = model.Address;
        user.DateOfBirth = model.DateOfBirth; user.IsActive = model.IsActive;
        user.CapNhatVao = DateTime.Now;
        if (!string.IsNullOrEmpty(password)) user.PasswordHash = _authService.HashPassword(password);

        // Sync roles
        var currentRoles = user.UserRoles.Select(ur => ur.RoleId).ToList();
        var newRoles = selectedRoles ?? new List<string>();
        foreach (var r in currentRoles.Except(newRoles)) await _roleService.RemoveFromUserAsync(id, r);
        foreach (var r in newRoles.Except(currentRoles)) await _roleService.AssignToUserAsync(id, r);

        // Sync phong ban
        var currentPbs = user.UserPhongBans.Where(upb => upb.IsActive).Select(upb => upb.PhongBanId).ToList();
        var newPbs = selectedPhongBans ?? new List<string>();
        foreach (var pbId in currentPbs.Except(newPbs))
        {
            var upb = user.UserPhongBans.FirstOrDefault(u => u.PhongBanId == pbId && u.IsActive);
            if (upb != null) { upb.IsActive = false; upb.RemovedAt = DateTime.Now; }
        }
        foreach (var pbId in newPbs.Except(currentPbs))
        {
            var existing = user.UserPhongBans.FirstOrDefault(u => u.PhongBanId == pbId);
            if (existing != null) { existing.IsActive = true; existing.AssignedAt = DateTime.Now; existing.RemovedAt = null; }
            else _context.UserPhongBan.Add(new UserPhongBan { Id = Guid.NewGuid().ToString(), UserId = id, PhongBanId = pbId });
        }

        await _context.SaveChangesAsync();
        return HandleAjaxResponse("Cập nhật người dùng thành công!");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "user.delete")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _context.User.FindAsync(id);
        if (user != null) { _context.User.Remove(user); await _context.SaveChangesAsync(); }
        if (IsAjaxRequest()) return JsonSuccess("Xóa người dùng thành công!");
        TempData["Success"] = "Xóa người dùng thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Policy = "user.create")]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0) return JsonError("File không hợp lệ");
        // Import logic placeholder
        return JsonSuccess("Import thành công!");
    }

    [HttpGet, Authorize(Policy = "user.create")]
    public IActionResult DownloadSample()
    {
        // Sample Excel - placeholder
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "UserImportSample.xlsx");
    }

    private async Task<IActionResult> PrepareCreateView(User model)
    {
        await PrepareEditViewBag(null);
        return View(model);
    }

    private async Task PrepareEditViewBag(string? userId)
    {
        ViewBag.Roles = await _roleService.GetAllAsync();
        ViewBag.ChucVus = await _context.ChucVu.Where(c => c.IsActive).OrderBy(c => c.Ma).ToListAsync();
        ViewBag.PhongBans = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ma).ToListAsync();
        if (userId != null)
        {
            ViewBag.SelectedRoles = await _context.UserRole.Where(ur => ur.UserId == userId).Select(ur => ur.RoleId).ToListAsync();
            ViewBag.SelectedPhongBans = await _context.UserPhongBan.Where(upb => upb.UserId == userId && upb.IsActive).Select(upb => upb.PhongBanId).ToListAsync();
        }
    }
}
