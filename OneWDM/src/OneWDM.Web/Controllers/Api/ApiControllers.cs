using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Web.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CaLamViecController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CaLamViecController(ApplicationDbContext context) => _context = context;

    [HttpGet("list")]
    public async Task<IActionResult> List()
    {
        var list = await _context.CaLamViec
            .Where(c => c.IsActive)
            .OrderBy(c => c.Ma)
            .Select(c => new { c.Id, c.Ma, c.Ten, c.MauHienThi })
            .ToListAsync();
        return Ok(list);
    }
}

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PhongBanApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public PhongBanApiController(ApplicationDbContext context) => _context = context;

    [HttpGet("list")]
    public async Task<IActionResult> List()
    {
        var list = await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten)
            .Select(p => new { p.Id, p.Ma, p.Ten }).ToListAsync();
        return Ok(list);
    }
}

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public PermissionsController(ApplicationDbContext context) => _context = context;

    [HttpGet("all")]
    public async Task<IActionResult> All()
    {
        var list = await _context.Permission
            .OrderBy(p => p.Group).ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Code, p.Name, p.Group, p.Description })
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("role/{roleId}")]
    public async Task<IActionResult> ByRole(string roleId)
    {
        var list = await _context.RolePermission
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => new { rp.Permission!.Id, rp.Permission.Code, rp.Permission.Name })
            .ToListAsync();
        return Ok(list);
    }
}
