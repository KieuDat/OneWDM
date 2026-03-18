using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OneWDM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLogTimeValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChamCongCheckLog");

            migrationBuilder.CreateTable(
                name: "LOG_TIMEVALIDATION",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FUNCTIONWPID = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CREATEDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RESULT = table.Column<byte>(type: "tinyint", nullable: false),
                    REASON = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TimeWork = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhongBanId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOG_TIMEVALIDATION", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LOG_TIMEVALIDATION_PhongBan_PhongBanId",
                        column: x => x.PhongBanId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LOG_TIMEVALIDATION_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LOG_TIMEVALIDATION_FUNCTIONWPID",
                table: "LOG_TIMEVALIDATION",
                column: "FUNCTIONWPID");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_TIMEVALIDATION_PhongBanId",
                table: "LOG_TIMEVALIDATION",
                column: "PhongBanId");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_TIMEVALIDATION_UserId_CREATEDATE",
                table: "LOG_TIMEVALIDATION",
                columns: new[] { "UserId", "CREATEDATE" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LOG_TIMEVALIDATION");

            migrationBuilder.CreateTable(
                name: "ChamCongCheckLog",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayLamViec = table.Column<DateOnly>(type: "date", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamCongCheckLog", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChamCongCheckLog_UserId_NgayLamViec",
                table: "ChamCongCheckLog",
                columns: new[] { "UserId", "NgayLamViec" });
        }
    }
}
