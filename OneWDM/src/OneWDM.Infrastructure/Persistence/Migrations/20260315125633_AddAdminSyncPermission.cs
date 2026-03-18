using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OneWDM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminSyncPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "CapNhatVao", "Code", "Description", "Group", "Name", "TaoVao" },
                values: new object[] { "perm-050", null, "admin.sync", null, "Hệ thống", "Đồng bộ dữ liệu HIS", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "AssignedAt", "CapNhatVao", "PermissionId", "RoleId", "TaoVao" },
                values: new object[] { "rp-admin-040", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-050", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermission",
                keyColumn: "Id",
                keyValue: "rp-admin-040");

            migrationBuilder.DeleteData(
                table: "Permission",
                keyColumn: "Id",
                keyValue: "perm-050");
        }
    }
}
