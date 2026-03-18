namespace OneWDM.Web.Authorization;

public static class Policies
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string HR = "HR";
    public const string Employee = "Employee";
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string HR = "HR";
    public const string Employee = "Employee";
}

public static class PermissionCodes
{
    // User
    public const string UserView = "user.view";
    public const string UserCreate = "user.create";
    public const string UserEdit = "user.edit";
    public const string UserDelete = "user.delete";
    // Role
    public const string RoleView = "role.view";
    public const string RoleCreate = "role.create";
    public const string RoleEdit = "role.edit";
    public const string RoleDelete = "role.delete";
    public const string PermissionManage = "permission.manage";
    // Position
    public const string PositionView = "position.view";
    public const string PositionManage = "position.manage";
    // Department
    public const string DepartmentView = "department.view";
    public const string DepartmentManage = "department.manage";
    // Attendance
    public const string CaLamViecView = "calamviec.view";
    public const string CaLamViecCreate = "calamviec.create";
    public const string CaLamViecEdit = "calamviec.edit";
    public const string CaLamViecDelete = "calamviec.delete";
    public const string CongKyView = "congky.view";
    public const string CongKyCreate = "congky.create";
    public const string CongKyEdit = "congky.edit";
    public const string CongKyDelete = "congky.delete";
    public const string CongNamView = "congnam.view";
    public const string CongNamCreate = "congnam.create";
    public const string CongNamEdit = "congnam.edit";
    public const string CongNamDelete = "congnam.delete";
    public const string CongNhatView = "congnhat.view";
    public const string CongNhatCreate = "congnhat.create";
    public const string CongNhatEdit = "congnhat.edit";
    public const string CongNhatDelete = "congnhat.delete";
    public const string CongDotXuatView = "congdotxuat.view";
    public const string CongDotXuatCreate = "congdotxuat.create";
    public const string CongDotXuatEdit = "congdotxuat.edit";
    public const string CongDotXuatDelete = "congdotxuat.delete";
    // Report
    public const string ReportView = "report.view";
    public const string ReportExport = "report.export";
    // Admin / HIS Sync
    public const string AdminSync = "admin.sync";
}
