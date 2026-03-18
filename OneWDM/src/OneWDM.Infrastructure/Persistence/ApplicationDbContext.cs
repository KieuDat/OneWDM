using Microsoft.EntityFrameworkCore;
using OneWDM.Domain.Entities;

namespace OneWDM.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> User { get; set; }
    public DbSet<Role> Role { get; set; }
    public DbSet<UserRole> UserRole { get; set; }
    public DbSet<UserPhongBan> UserPhongBan { get; set; }
    public DbSet<NhanSuChamCong> NhanSuChamCong { get; set; }
    public DbSet<Permission> Permission { get; set; }
    public DbSet<RolePermission> RolePermission { get; set; }
    public DbSet<PhongBan> PhongBan { get; set; }
    public DbSet<ChucVu> ChucVu { get; set; }

    public DbSet<DM_Nam> Nam { get; set; }
    public DbSet<CaLamViec> CaLamViec { get; set; }
    public DbSet<ThoiGianTrongCa> ThoiGianTrongCa { get; set; }
    public DbSet<CongNam> CongNam { get; set; }
    public DbSet<CongKy> CongKy { get; set; }
    public DbSet<PhongKy> PhongKy { get; set; }
    public DbSet<NhanSuPhongKy> NhanSuPhongKy { get; set; }
    public DbSet<CongNhat> CongNhat { get; set; }
    public DbSet<CongDotXuat> CongDotXuat { get; set; }
    public DbSet<Log_TimeValidatetion> Log_TimeValidatetion { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var adminRoleId = "role-admin-001";
        var managerRoleId = "role-manager-002";
        var hrRoleId = "role-hr-003";
        var employeeRoleId = "role-employee-004";
        var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = adminRoleId, Name = "Admin", Description = "Quản trị viên - Toàn quyền hệ thống", TaoVao = seedDate },
            new Role { Id = managerRoleId, Name = "Manager", Description = "Quản lý - Quản lý nhân viên và báo cáo", TaoVao = seedDate },
            new Role { Id = hrRoleId, Name = "HR", Description = "Nhân sự - Quản lý thông tin nhân viên", TaoVao = seedDate },
            new Role { Id = employeeRoleId, Name = "Employee", Description = "Nhân viên - Xem thông tin cá nhân", TaoVao = seedDate }
        );

        var permissions = new[]
        {
            new Permission { Id = "perm-001", Code = "user.view", Name = "Xem người dùng", Group = "Người dùng", TaoVao = seedDate },
            new Permission { Id = "perm-002", Code = "user.create", Name = "Tạo người dùng", Group = "Người dùng", TaoVao = seedDate },
            new Permission { Id = "perm-003", Code = "user.edit", Name = "Sửa người dùng", Group = "Người dùng", TaoVao = seedDate },
            new Permission { Id = "perm-004", Code = "user.delete", Name = "Xóa người dùng", Group = "Người dùng", TaoVao = seedDate },
            new Permission { Id = "perm-005", Code = "role.view", Name = "Xem vai trò", Group = "Vai trò", TaoVao = seedDate },
            new Permission { Id = "perm-006", Code = "role.create", Name = "Tạo vai trò", Group = "Vai trò", TaoVao = seedDate },
            new Permission { Id = "perm-007", Code = "role.edit", Name = "Sửa vai trò", Group = "Vai trò", TaoVao = seedDate },
            new Permission { Id = "perm-008", Code = "role.delete", Name = "Xóa vai trò", Group = "Vai trò", TaoVao = seedDate },
            new Permission { Id = "perm-009", Code = "permission.manage", Name = "Quản lý quyền", Group = "Vai trò", TaoVao = seedDate },
            new Permission { Id = "perm-010", Code = "position.view", Name = "Xem chức vụ", Group = "Chức vụ", TaoVao = seedDate },
            new Permission { Id = "perm-011", Code = "position.manage", Name = "Quản lý chức vụ", Group = "Chức vụ", TaoVao = seedDate },
            new Permission { Id = "perm-012", Code = "position.create", Name = "Tạo chức vụ", Group = "Chức vụ", TaoVao = seedDate },
            new Permission { Id = "perm-013", Code = "position.delete", Name = "Xóa chức vụ", Group = "Chức vụ", TaoVao = seedDate },
            new Permission { Id = "perm-014", Code = "department.view", Name = "Xem phòng ban", Group = "Phòng ban", TaoVao = seedDate },
            new Permission { Id = "perm-015", Code = "department.manage", Name = "Quản lý phòng ban", Group = "Phòng ban", TaoVao = seedDate },
            new Permission { Id = "perm-016", Code = "general.view", Name = "Xem chung", Group = "General", TaoVao = seedDate },
            new Permission { Id = "perm-017", Code = "general.access", Name = "Truy cập chung", Group = "General", TaoVao = seedDate },
            new Permission { Id = "perm-020", Code = "report.view", Name = "Xem báo cáo", Group = "Report", TaoVao = seedDate },
            new Permission { Id = "perm-021", Code = "report.export", Name = "Xuất báo cáo", Group = "Report", TaoVao = seedDate },
            new Permission { Id = "perm-022", Code = "system.settings", Name = "Cài đặt hệ thống", Group = "System", TaoVao = seedDate },
            new Permission { Id = "perm-023", Code = "calamviec.view", Name = "Xem ca làm việc", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-024", Code = "calamviec.create", Name = "Tạo ca làm việc", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-025", Code = "calamviec.edit", Name = "Sửa ca làm việc", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-026", Code = "calamviec.delete", Name = "Xóa ca làm việc", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-027", Code = "congky.view", Name = "Xem công kỳ", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-028", Code = "congky.create", Name = "Tạo công kỳ", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-029", Code = "congky.edit", Name = "Sửa công kỳ", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-030", Code = "congky.delete", Name = "Xóa công kỳ", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-031", Code = "congnam.view", Name = "Xem công năm", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-032", Code = "congnam.create", Name = "Tạo công năm", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-033", Code = "congnam.edit", Name = "Sửa công năm", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-034", Code = "congnam.delete", Name = "Xóa công năm", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-035", Code = "congnhat.view", Name = "Xem công nhật", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-036", Code = "congnhat.create", Name = "Tạo công nhật", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-037", Code = "congnhat.edit", Name = "Sửa công nhật", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-038", Code = "congnhat.delete", Name = "Xóa công nhật", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-039", Code = "congdotxuat.view", Name = "Xem công đột xuất", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-040", Code = "congdotxuat.create", Name = "Tạo công đột xuất", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-041", Code = "congdotxuat.edit", Name = "Sửa công đột xuất", Group = "Chấm công", TaoVao = seedDate },
            new Permission { Id = "perm-042", Code = "congdotxuat.delete", Name = "Xóa công đột xuất", Group = "Chấm công", TaoVao = seedDate },
            // Admin / HIS Sync
            new Permission { Id = "perm-050", Code = "admin.sync", Name = "Đồng bộ dữ liệu HIS", Group = "Hệ thống", TaoVao = seedDate },
        };
        modelBuilder.Entity<Permission>().HasData(permissions);

        // Admin gets all permissions
        var adminRolePermissions = permissions.Select((p, i) => new RolePermission
        {
            Id = $"rp-admin-{i:000}",
            RoleId = adminRoleId,
            PermissionId = p.Id,
            TaoVao = seedDate,
            AssignedAt = seedDate
        }).ToList();
        modelBuilder.Entity<RolePermission>().HasData(adminRolePermissions);

        // Manager permissions
        var managerPerms = new[] { "perm-010", "perm-011", "perm-012", "perm-014", "perm-015", "perm-016", "perm-017", "perm-020", "perm-021", "perm-023", "perm-027", "perm-028", "perm-029", "perm-031", "perm-032", "perm-033", "perm-035", "perm-036", "perm-037", "perm-039", "perm-040", "perm-041" };
        modelBuilder.Entity<RolePermission>().HasData(managerPerms.Select((pid, i) => new RolePermission { Id = $"rp-mgr-{i:000}", RoleId = managerRoleId, PermissionId = pid, TaoVao = seedDate, AssignedAt = seedDate }));

        // HR permissions
        var hrPerms = new[] { "perm-001", "perm-002", "perm-003", "perm-010", "perm-011", "perm-012", "perm-013", "perm-014", "perm-023", "perm-024", "perm-025", "perm-026", "perm-027", "perm-028", "perm-029", "perm-030", "perm-031", "perm-032", "perm-033", "perm-034", "perm-035", "perm-036", "perm-037", "perm-038", "perm-039", "perm-040", "perm-041", "perm-042" };
        modelBuilder.Entity<RolePermission>().HasData(hrPerms.Select((pid, i) => new RolePermission { Id = $"rp-hr-{i:000}", RoleId = hrRoleId, PermissionId = pid, TaoVao = seedDate, AssignedAt = seedDate }));

        // Employee permissions
        var employeePerms = new[] { "perm-016", "perm-023", "perm-027", "perm-031", "perm-035", "perm-039" };
        modelBuilder.Entity<RolePermission>().HasData(employeePerms.Select((pid, i) => new RolePermission { Id = $"rp-emp-{i:000}", RoleId = employeeRoleId, PermissionId = pid, TaoVao = seedDate, AssignedAt = seedDate }));
    }
}

