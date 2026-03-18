using Microsoft.EntityFrameworkCore;
using OneWDM.Application.Interfaces;
using OneWDM.Domain.Common;
using OneWDM.Domain.Entities;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Infrastructure.Services;

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _context;
    public PermissionService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Permission>> GetAllAsync() =>
        await _context.Permission.OrderBy(p => p.Group).ThenBy(p => p.Name).ToListAsync();

    public async Task<IEnumerable<Permission>> GetByRoleAsync(string roleId) =>
        await _context.RolePermission
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.Permission!)
            .ToListAsync();

    public async Task<Result> AssignToRoleAsync(string roleId, IEnumerable<string> permissionIds)
    {
        var existing = await _context.RolePermission.Where(rp => rp.RoleId == roleId).ToListAsync();
        _context.RolePermission.RemoveRange(existing);

        var newPerms = permissionIds.Select(pid => new RolePermission
        {
            Id = Guid.NewGuid().ToString(),
            RoleId = roleId,
            PermissionId = pid,
            AssignedAt = DateTime.Now
        });
        _context.RolePermission.AddRange(newPerms);
        await _context.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<IEnumerable<string>> GetCodesForUserAsync(string userId) =>
        await _context.UserRole
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role!.RolePermissions)
            .Select(rp => rp.Permission!.Code)
            .Distinct().ToListAsync();
}

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _context;
    public RoleService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Role>> GetAllAsync() =>
        await _context.Role.OrderBy(r => r.Name).ToListAsync();

    public async Task<Role?> GetWithPermissionsAsync(string id) =>
        await _context.Role.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Result> AssignToUserAsync(string userId, string roleId)
    {
        var exists = await _context.UserRole.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        if (!exists)
        {
            _context.UserRole.Add(new UserRole { Id = Guid.NewGuid().ToString(), UserId = userId, RoleId = roleId });
            await _context.SaveChangesAsync();
        }
        return Result.Success();
    }

    public async Task<Result> RemoveFromUserAsync(string userId, string roleId)
    {
        var userRole = await _context.UserRole.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        if (userRole != null)
        {
            _context.UserRole.Remove(userRole);
            await _context.SaveChangesAsync();
        }
        return Result.Success();
    }
}

public class ThemeService : IThemeService
{
    private readonly Microsoft.Extensions.Configuration.IConfiguration _config;
    public ThemeService(Microsoft.Extensions.Configuration.IConfiguration config) => _config = config;

    public ThemeConfig GetConfig() => new ThemeConfig
    {
        PrimaryColor = _config["Theme:PrimaryColor"] ?? "#4682B4",
        PrimaryColorDark = _config["Theme:PrimaryColorDark"] ?? "#3570A3",
        PrimaryColorLight = _config["Theme:PrimaryColorLight"] ?? "#5A92C5",
        PrimaryColorHover = _config["Theme:PrimaryColorHover"] ?? "#3A6FA5"
    };
}
