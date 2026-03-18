using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OneWDM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameTableToLog_TimeValidatetion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Doi ten bang (giu nguyen du lieu)
            migrationBuilder.RenameTable(
                name: "LOG_TIMEVALIDATION",
                newName: "Log_TimeValidatetion");

            // Doi ten cac Index
            migrationBuilder.RenameIndex(
                name: "IX_LOG_TIMEVALIDATION_FUNCTIONWPID",
                table: "Log_TimeValidatetion",
                newName: "IX_Log_TimeValidatetion_FUNCTIONWPID");

            migrationBuilder.RenameIndex(
                name: "IX_LOG_TIMEVALIDATION_PhongBanId",
                table: "Log_TimeValidatetion",
                newName: "IX_Log_TimeValidatetion_PhongBanId");

            migrationBuilder.RenameIndex(
                name: "IX_LOG_TIMEVALIDATION_UserId_CREATEDATE",
                table: "Log_TimeValidatetion",
                newName: "IX_Log_TimeValidatetion_UserId_CREATEDATE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback: doi lai ve LOG_TIMEVALIDATION
            migrationBuilder.RenameIndex(
                name: "IX_Log_TimeValidatetion_UserId_CREATEDATE",
                table: "Log_TimeValidatetion",
                newName: "IX_LOG_TIMEVALIDATION_UserId_CREATEDATE");

            migrationBuilder.RenameIndex(
                name: "IX_Log_TimeValidatetion_PhongBanId",
                table: "Log_TimeValidatetion",
                newName: "IX_LOG_TIMEVALIDATION_PhongBanId");

            migrationBuilder.RenameIndex(
                name: "IX_Log_TimeValidatetion_FUNCTIONWPID",
                table: "Log_TimeValidatetion",
                newName: "IX_LOG_TIMEVALIDATION_FUNCTIONWPID");

            migrationBuilder.RenameTable(
                name: "Log_TimeValidatetion",
                newName: "LOG_TIMEVALIDATION");
        }
    }
}
