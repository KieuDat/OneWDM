using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;
using OneWDM.Domain.Interfaces;
using OneWDM.Infrastructure.Persistence;

namespace OneWDM.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    public UserRepository(ApplicationDbContext context) => _context = context;

    public async Task<User?> GetByIdAsync(string id) =>
        await _context.User.Include(u => u.ChucVu).Include(u => u.UserRoles).ThenInclude(ur => ur.Role).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IEnumerable<User>> GetAllAsync() =>
        await _context.User.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).Include(u => u.ChucVu).OrderByDescending(u => u.TaoVao).ToListAsync();

    public async Task<User> AddAsync(User entity)
    {
        _context.User.Add(entity);
        return entity;
    }

    public async Task UpdateAsync(User entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task DeleteAsync(string id)
    {
        var entity = await _context.User.FindAsync(id);
        if (entity != null) _context.User.Remove(entity);
    }

    public async Task<bool> ExistsAsync(string id) =>
        await _context.User.AnyAsync(e => e.Id == id);

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _context.User.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.User.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<IEnumerable<User>> GetActiveUsersAsync() =>
        await _context.User.Where(u => u.IsActive).Include(u => u.ChucVu).OrderBy(u => u.FullName).ToListAsync();

    public async Task<User?> GetWithRolesAsync(string id) =>
        await _context.User.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).Include(u => u.ChucVu).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IEnumerable<User>> SearchAsync(string searchTerm)
    {
        var st = searchTerm.Trim().ToLower();
        return await _context.User
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Include(u => u.ChucVu)
            .Where(u =>
                (u.Ma != null && u.Ma.ToLower().Contains(st)) ||
                (u.Username != null && u.Username.ToLower().Contains(st)) ||
                (u.FullName != null && u.FullName.ToLower().Contains(st)) ||
                (u.Email != null && u.Email.ToLower().Contains(st)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(st)))
            .OrderByDescending(u => u.TaoVao).ToListAsync();
    }

    public async Task<bool> UsernameExistsAsync(string username, string? excludeId = null) =>
        await _context.User.AnyAsync(u => u.Username == username && (excludeId == null || u.Id != excludeId));

    public async Task<bool> EmailExistsAsync(string email, string? excludeId = null) =>
        await _context.User.AnyAsync(u => u.Email == email && (excludeId == null || u.Id != excludeId));
}

public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;
    public RoleRepository(ApplicationDbContext context) => _context = context;

    public async Task<Role?> GetByIdAsync(string id) => await _context.Role.FindAsync(id);
    public async Task<IEnumerable<Role>> GetAllAsync() => await _context.Role.OrderBy(r => r.Name).ToListAsync();
    public async Task<IEnumerable<Role>> GetAllActiveAsync() => await _context.Role.Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync();

    public async Task<Role?> GetWithPermissionsAsync(string id) =>
        await _context.Role.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Role> AddAsync(Role entity) { _context.Role.Add(entity); return entity; }
    public async Task UpdateAsync(Role entity) { _context.Entry(entity).State = EntityState.Modified; }
    public async Task DeleteAsync(string id) { var e = await _context.Role.FindAsync(id); if (e != null) _context.Role.Remove(e); }
    public async Task<bool> ExistsAsync(string id) => await _context.Role.AnyAsync(e => e.Id == id);

    public async Task AssignToUserAsync(string userId, string roleId)
    {
        var exists = await _context.UserRole.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        if (!exists)
        {
            _context.UserRole.Add(new UserRole { Id = Guid.NewGuid().ToString(), UserId = userId, RoleId = roleId });
        }
    }

    public async Task RemoveFromUserAsync(string userId, string roleId)
    {
        var userRole = await _context.UserRole.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        if (userRole != null) _context.UserRole.Remove(userRole);
    }

    public async Task<IEnumerable<string>> GetUserPermissionCodesAsync(string userId)
    {
        return await _context.UserRole
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role!.RolePermissions)
            .Select(rp => rp.Permission!.Code)
            .Distinct().ToListAsync();
    }
}

public class PhongBanRepository : IPhongBanRepository
{
    private readonly ApplicationDbContext _context;
    public PhongBanRepository(ApplicationDbContext context) => _context = context;

    public async Task<PhongBan?> GetByIdAsync(string id) => await _context.PhongBan.Include(p => p.Parent).FirstOrDefaultAsync(p => p.Id == id);
    public async Task<IEnumerable<PhongBan>> GetAllAsync() => await _context.PhongBan.Include(p => p.Parent).OrderBy(p => p.Ten).ToListAsync();
    public async Task<IEnumerable<PhongBan>> GetActiveAsync() => await _context.PhongBan.Where(p => p.IsActive).OrderBy(p => p.Ten).ToListAsync();

    public async Task<PhongBan?> GetWithDetailsAsync(string id) =>
        await _context.PhongBan.Include(p => p.Parent).Include(p => p.Children).Include(p => p.UserPhongBans).ThenInclude(upb => upb.User).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> MaExistsAsync(string ma, string? excludeId = null) =>
        await _context.PhongBan.AnyAsync(p => p.Ma == ma && (excludeId == null || p.Id != excludeId));

    public async Task<IEnumerable<PhongBan>> SearchAsync(string searchTerm)
    {
        var st = searchTerm.Trim().ToLower();
        return await _context.PhongBan.Include(p => p.Parent)
            .Where(p => (p.Ma != null && p.Ma.ToLower().Contains(st)) || (p.Ten != null && p.Ten.ToLower().Contains(st)) || (p.GhiChu != null && p.GhiChu.ToLower().Contains(st)))
            .OrderBy(p => p.Ten).ToListAsync();
    }

    public async Task AddUserAsync(string phongBanId, string userId, string? ghiChu = null)
    {
        var existing = await _context.UserPhongBan.FirstOrDefaultAsync(upb => upb.UserId == userId && upb.PhongBanId == phongBanId);
        if (existing != null)
        {
            existing.IsActive = true;
            existing.AssignedAt = DateTime.Now;
            existing.RemovedAt = null;
            existing.GhiChu = ghiChu;
        }
        else
        {
            _context.UserPhongBan.Add(new UserPhongBan { Id = Guid.NewGuid().ToString(), UserId = userId, PhongBanId = phongBanId, GhiChu = ghiChu });
        }
    }

    public async Task RemoveUserAsync(string userPhongBanId)
    {
        var upb = await _context.UserPhongBan.FindAsync(userPhongBanId);
        if (upb != null)
        {
            upb.IsActive = false;
            upb.RemovedAt = DateTime.Now;
        }
    }

    public async Task<PhongBan> AddAsync(PhongBan entity) { _context.PhongBan.Add(entity); return entity; }
    public async Task UpdateAsync(PhongBan entity) { _context.Entry(entity).State = EntityState.Modified; }
    public async Task DeleteAsync(string id) { var e = await _context.PhongBan.FindAsync(id); if (e != null) _context.PhongBan.Remove(e); }
    public async Task<bool> ExistsAsync(string id) => await _context.PhongBan.AnyAsync(e => e.Id == id);
}

public class CongNhatRepository : ICongNhatRepository
{
    private readonly ApplicationDbContext _context;
    public CongNhatRepository(ApplicationDbContext context) => _context = context;

    public async Task<CongNhat?> GetByIdAsync(string id) => await _context.CongNhat.Include(c => c.CaLamViec).Include(c => c.User).FirstOrDefaultAsync(c => c.Id == id);
    public async Task<IEnumerable<CongNhat>> GetAllAsync() => await _context.CongNhat.ToListAsync();
    public async Task<CongNhat> AddAsync(CongNhat entity) { _context.CongNhat.Add(entity); return entity; }
    public async Task UpdateAsync(CongNhat entity) { _context.Entry(entity).State = EntityState.Modified; }
    public async Task DeleteAsync(string id) { var e = await _context.CongNhat.FindAsync(id); if (e != null) _context.CongNhat.Remove(e); }
    public async Task<bool> ExistsAsync(string id) => await _context.CongNhat.AnyAsync(e => e.Id == id);

    public async Task<IEnumerable<CongNhat>> GetByCongKyAsync(string congKyId) =>
        await _context.CongNhat.Where(c => c.CongKyId == congKyId).Include(c => c.CaLamViec).ToListAsync();

    public async Task<CongNhat?> GetByUserDateAsync(string userId, string phongBanId, string congKyId, DateOnly date) =>
        await _context.CongNhat.Include(c => c.CaLamViec).FirstOrDefaultAsync(c => c.UserId == userId && c.PhongBanId == phongBanId && c.CongKyId == congKyId && c.NgayLamViec == date);
}

public class CongKyRepository : ICongKyRepository
{
    private readonly ApplicationDbContext _context;
    public CongKyRepository(ApplicationDbContext context) => _context = context;

    public async Task<CongKy?> GetByIdAsync(string id) => await _context.CongKy.Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan).FirstOrDefaultAsync(c => c.Id == id);
    public async Task<IEnumerable<CongKy>> GetAllAsync() => await _context.CongKy.Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan).OrderByDescending(c => c.TuNgay).ToListAsync();
    public async Task<CongKy> AddAsync(CongKy entity) { _context.CongKy.Add(entity); return entity; }
    public async Task UpdateAsync(CongKy entity) { _context.Entry(entity).State = EntityState.Modified; }
    public async Task DeleteAsync(string id) { var e = await _context.CongKy.FindAsync(id); if (e != null) _context.CongKy.Remove(e); }
    public async Task<bool> ExistsAsync(string id) => await _context.CongKy.AnyAsync(e => e.Id == id);

    public async Task<IEnumerable<CongKy>> GetByPhongBanAsync(IEnumerable<string> phongBanIds) =>
        await _context.CongKy.Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan)
            .Where(c => c.PhongKys.Any(pk => phongBanIds.Contains(pk.PhongBanId)))
            .OrderByDescending(c => c.TuNgay).ToListAsync();

    public async Task<CongKy?> GetWithDetailsAsync(string id) =>
        await _context.CongKy.Include(c => c.PhongKys).ThenInclude(pk => pk.PhongBan)
            .Include(c => c.PhongKys).ThenInclude(pk => pk.NhanSuPhongKys).ThenInclude(nspk => nspk.NhanSu)
            .FirstOrDefaultAsync(c => c.Id == id);
}
