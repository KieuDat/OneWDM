using OneWDM.Domain.Common;
using OneWDM.Domain.Entities;

namespace OneWDM.Domain.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetActiveUsersAsync();
    Task<User?> GetWithRolesAsync(string id);
    Task<IEnumerable<User>> SearchAsync(string searchTerm);
    Task<bool> UsernameExistsAsync(string username, string? excludeId = null);
    Task<bool> EmailExistsAsync(string email, string? excludeId = null);
}

public interface IRoleRepository : IRepository<Role>
{
    Task<IEnumerable<Role>> GetAllActiveAsync();
    Task<Role?> GetWithPermissionsAsync(string id);
    Task AssignToUserAsync(string userId, string roleId);
    Task RemoveFromUserAsync(string userId, string roleId);
    Task<IEnumerable<string>> GetUserPermissionCodesAsync(string userId);
}

public interface IPhongBanRepository : IRepository<PhongBan>
{
    Task<IEnumerable<PhongBan>> GetActiveAsync();
    Task<PhongBan?> GetWithDetailsAsync(string id);
    Task<bool> MaExistsAsync(string ma, string? excludeId = null);
    Task<IEnumerable<PhongBan>> SearchAsync(string searchTerm);
    Task AddUserAsync(string phongBanId, string userId, string? ghiChu = null);
    Task RemoveUserAsync(string userPhongBanId);
}

public interface ICongNhatRepository : IRepository<CongNhat>
{
    Task<IEnumerable<CongNhat>> GetByCongKyAsync(string congKyId);
    Task<CongNhat?> GetByUserDateAsync(string userId, string phongBanId, string congKyId, DateOnly date);
}

public interface ICongKyRepository : IRepository<CongKy>
{
    Task<IEnumerable<CongKy>> GetByPhongBanAsync(IEnumerable<string> phongBanIds);
    Task<CongKy?> GetWithDetailsAsync(string id);
}

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    IPhongBanRepository PhongBans { get; }
    ICongNhatRepository CongNhats { get; }
    ICongKyRepository CongKys { get; }
    Task<int> SaveChangesAsync();
}
