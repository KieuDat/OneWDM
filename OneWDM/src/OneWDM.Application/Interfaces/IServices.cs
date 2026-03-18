using OneWDM.Domain.Common;

namespace OneWDM.Application.Interfaces;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    bool VerifyPasswordSHA(string password, string sha256Hash);
}

public interface ICurrentUserService
{
    string? UserId { get; }
    string? Username { get; }
    bool IsAuthenticated { get; }
    bool HasPermission(string permissionCode);
}

public interface IPermissionService
{
    Task<IEnumerable<Domain.Entities.Permission>> GetAllAsync();
    Task<IEnumerable<Domain.Entities.Permission>> GetByRoleAsync(string roleId);
    Task<Result> AssignToRoleAsync(string roleId, IEnumerable<string> permissionIds);
    Task<IEnumerable<string>> GetCodesForUserAsync(string userId);
}

public interface IRoleService
{
    Task<IEnumerable<Domain.Entities.Role>> GetAllAsync();
    Task<Domain.Entities.Role?> GetWithPermissionsAsync(string id);
    Task<Result> AssignToUserAsync(string userId, string roleId);
    Task<Result> RemoveFromUserAsync(string userId, string roleId);
}

public interface IHISSyncService
{
    Task<SyncResult> SyncAllAsync();
    Task<SyncResult> SyncChucVuAsync();
    Task<SyncResult> SyncPhongBanAsync();
    Task<SyncResult> SyncUserAsync();
    Task<SyncResult> SyncUserPhongBanAsync();
}

public class SyncResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ChucVuAdded { get; set; }
    public int ChucVuUpdated { get; set; }
    public int PhongBanAdded { get; set; }
    public int PhongBanUpdated { get; set; }
    public int UserAdded { get; set; }
    public int UserUpdated { get; set; }
    public int UserPhongBanAdded { get; set; }
    public List<string> Warnings { get; set; } = new();
}

public interface IThemeService
{
    Domain.Entities.ThemeConfig GetConfig();
}

public interface IFileExportService
{
    byte[] ExportChamCongReport(object data);
    byte[] GenerateSamplePhongBan();
    byte[] GenerateSampleUser();
}

public interface IFileImportService
{
    Task<ImportResult> ImportPhongBanAsync(Stream fileStream);
    Task<ImportResult> ImportUserAsync(Stream fileStream);
}

public class ImportResult
{
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public int Total => Inserted + Updated;
    public List<string> Errors { get; set; } = new();
}
