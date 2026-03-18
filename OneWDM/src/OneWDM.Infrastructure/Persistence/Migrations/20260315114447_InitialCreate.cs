using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OneWDM.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaLamViec",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MauHienThi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaLamViec", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChamCongCheckLog",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NgayLamViec = table.Column<DateOnly>(type: "date", nullable: false),
                    ThoiDiem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamCongCheckLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChucVu",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChucVu", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nam",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nam", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Group = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PhongBan",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongBan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhongBan_PhongBan_ParentId",
                        column: x => x.ParentId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ThoiGianTrongCa",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CaLamViecId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    GioBatDau = table.Column<TimeOnly>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeOnly>(type: "time", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThoiGianTrongCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThoiGianTrongCa_CaLamViec_CaLamViecId",
                        column: x => x.CaLamViecId,
                        principalTable: "CaLamViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Ma = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash_SHA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChucVuId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_ChucVu_ChucVuId",
                        column: x => x.ChucVuId,
                        principalTable: "ChucVu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RolePermission",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PermissionId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermission_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CongKy",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NamId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TuNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    DenNgay = table.Column<DateOnly>(type: "date", nullable: false),
                    SoCong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaoBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    XemXetBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    XemXetVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuyetBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DuyetVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongKy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongKy_Nam_NamId",
                        column: x => x.NamId,
                        principalTable: "Nam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongKy_User_DuyetBoiId",
                        column: x => x.DuyetBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongKy_User_TaoBoiId",
                        column: x => x.TaoBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongKy_User_XemXetBoiId",
                        column: x => x.XemXetBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CongNam",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NamId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NhanVienId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DonViChamCongId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    SoCong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaoBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    XemXetBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    XemXetVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuyetBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DuyetVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongNam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongNam_Nam_NamId",
                        column: x => x.NamId,
                        principalTable: "Nam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNam_PhongBan_DonViChamCongId",
                        column: x => x.DonViChamCongId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNam_User_DuyetBoiId",
                        column: x => x.DuyetBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNam_User_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNam_User_TaoBoiId",
                        column: x => x.TaoBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNam_User_XemXetBoiId",
                        column: x => x.XemXetBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhanSuChamCong",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PhongBanId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanSuChamCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhanSuChamCong_PhongBan_PhongBanId",
                        column: x => x.PhongBanId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NhanSuChamCong_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPhongBan",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PhongBanId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPhongBan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPhongBan_PhongBan_PhongBanId",
                        column: x => x.PhongBanId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPhongBan_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CongDotXuat",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CongKyId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NgayLamViec = table.Column<DateOnly>(type: "date", nullable: false),
                    GioBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongGioLam = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongDotXuat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongDotXuat_CongKy_CongKyId",
                        column: x => x.CongKyId,
                        principalTable: "CongKy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CongDotXuat_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CongNhat",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CongKyId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PhongBanId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NgayLamViec = table.Column<DateOnly>(type: "date", nullable: false),
                    CaLamViecId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    SoCong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaoBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CapNhatBoiId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongNhat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongNhat_CaLamViec_CaLamViecId",
                        column: x => x.CaLamViecId,
                        principalTable: "CaLamViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNhat_CongKy_CongKyId",
                        column: x => x.CongKyId,
                        principalTable: "CongKy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CongNhat_User_CapNhatBoiId",
                        column: x => x.CapNhatBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNhat_User_TaoBoiId",
                        column: x => x.TaoBoiId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CongNhat_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhongKy",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CongKyId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PhongBanId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NguoiPhuTrachId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhongKy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhongKy_CongKy_CongKyId",
                        column: x => x.CongKyId,
                        principalTable: "CongKy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhongKy_PhongBan_PhongBanId",
                        column: x => x.PhongBanId,
                        principalTable: "PhongBan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhongKy_User_NguoiPhuTrachId",
                        column: x => x.NguoiPhuTrachId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "NhanSuPhongKy",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PhongKyId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NhanSuId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    NgayBatDau = table.Column<DateOnly>(type: "date", nullable: false),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true),
                    ChucVu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TaoVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapNhatVao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanSuPhongKy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NhanSuPhongKy_PhongKy_PhongKyId",
                        column: x => x.PhongKyId,
                        principalTable: "PhongKy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NhanSuPhongKy_User_NhanSuId",
                        column: x => x.NhanSuId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Permission",
                columns: new[] { "Id", "CapNhatVao", "Code", "Description", "Group", "Name", "TaoVao" },
                values: new object[,]
                {
                    { "perm-001", null, "user.view", null, "Người dùng", "Xem người dùng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-002", null, "user.create", null, "Người dùng", "Tạo người dùng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-003", null, "user.edit", null, "Người dùng", "Sửa người dùng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-004", null, "user.delete", null, "Người dùng", "Xóa người dùng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-005", null, "role.view", null, "Vai trò", "Xem vai trò", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-006", null, "role.create", null, "Vai trò", "Tạo vai trò", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-007", null, "role.edit", null, "Vai trò", "Sửa vai trò", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-008", null, "role.delete", null, "Vai trò", "Xóa vai trò", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-009", null, "permission.manage", null, "Vai trò", "Quản lý quyền", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-010", null, "position.view", null, "Chức vụ", "Xem chức vụ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-011", null, "position.manage", null, "Chức vụ", "Quản lý chức vụ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-012", null, "position.create", null, "Chức vụ", "Tạo chức vụ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-013", null, "position.delete", null, "Chức vụ", "Xóa chức vụ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-014", null, "department.view", null, "Phòng ban", "Xem phòng ban", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-015", null, "department.manage", null, "Phòng ban", "Quản lý phòng ban", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-016", null, "general.view", null, "General", "Xem chung", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-017", null, "general.access", null, "General", "Truy cập chung", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-020", null, "report.view", null, "Report", "Xem báo cáo", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-021", null, "report.export", null, "Report", "Xuất báo cáo", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-022", null, "system.settings", null, "System", "Cài đặt hệ thống", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-023", null, "calamviec.view", null, "Chấm công", "Xem ca làm việc", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-024", null, "calamviec.create", null, "Chấm công", "Tạo ca làm việc", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-025", null, "calamviec.edit", null, "Chấm công", "Sửa ca làm việc", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-026", null, "calamviec.delete", null, "Chấm công", "Xóa ca làm việc", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-027", null, "congky.view", null, "Chấm công", "Xem công kỳ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-028", null, "congky.create", null, "Chấm công", "Tạo công kỳ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-029", null, "congky.edit", null, "Chấm công", "Sửa công kỳ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-030", null, "congky.delete", null, "Chấm công", "Xóa công kỳ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-031", null, "congnam.view", null, "Chấm công", "Xem công năm", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-032", null, "congnam.create", null, "Chấm công", "Tạo công năm", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-033", null, "congnam.edit", null, "Chấm công", "Sửa công năm", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-034", null, "congnam.delete", null, "Chấm công", "Xóa công năm", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-035", null, "congnhat.view", null, "Chấm công", "Xem công nhật", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-036", null, "congnhat.create", null, "Chấm công", "Tạo công nhật", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-037", null, "congnhat.edit", null, "Chấm công", "Sửa công nhật", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-038", null, "congnhat.delete", null, "Chấm công", "Xóa công nhật", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-039", null, "congdotxuat.view", null, "Chấm công", "Xem công đột xuất", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-040", null, "congdotxuat.create", null, "Chấm công", "Tạo công đột xuất", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-041", null, "congdotxuat.edit", null, "Chấm công", "Sửa công đột xuất", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "perm-042", null, "congdotxuat.delete", null, "Chấm công", "Xóa công đột xuất", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "Id", "CapNhatVao", "Description", "IsActive", "Name", "TaoVao" },
                values: new object[,]
                {
                    { "role-admin-001", null, "Quản trị viên - Toàn quyền hệ thống", true, "Admin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "role-employee-004", null, "Nhân viên - Xem thông tin cá nhân", true, "Employee", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "role-hr-003", null, "Nhân sự - Quản lý thông tin nhân viên", true, "HR", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "role-manager-002", null, "Quản lý - Quản lý nhân viên và báo cáo", true, "Manager", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "RolePermission",
                columns: new[] { "Id", "AssignedAt", "CapNhatVao", "PermissionId", "RoleId", "TaoVao" },
                values: new object[,]
                {
                    { "rp-admin-000", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-001", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-002", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-003", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-004", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-005", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-006", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-007", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-008", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-009", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-010", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-011", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-011", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-012", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-012", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-013", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-013", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-014", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-014", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-015", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-015", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-016", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-016", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-017", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-017", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-020", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-018", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-021", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-019", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-022", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-020", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-023", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-021", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-024", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-022", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-025", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-023", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-026", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-027", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-025", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-028", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-026", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-029", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-027", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-030", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-028", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-031", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-029", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-032", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-030", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-033", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-031", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-034", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-032", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-035", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-033", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-036", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-034", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-037", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-035", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-038", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-036", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-039", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-037", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-040", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-038", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-041", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-admin-039", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-042", "role-admin-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-000", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-016", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-023", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-027", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-031", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-035", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-emp-005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-039", "role-employee-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-000", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-001", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-002", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-003", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-010", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-011", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-012", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-013", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-014", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-023", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-024", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-025", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-011", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-026", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-012", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-027", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-013", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-028", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-014", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-029", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-015", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-030", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-016", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-031", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-017", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-032", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-018", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-033", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-019", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-034", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-020", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-035", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-021", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-036", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-022", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-037", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-023", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-038", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-039", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-025", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-040", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-026", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-041", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-hr-027", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-042", "role-hr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-000", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-010", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-011", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-012", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-014", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-015", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-016", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-017", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-020", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-021", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-023", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-027", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-011", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-028", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-012", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-029", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-013", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-031", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-014", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-032", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-015", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-033", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-016", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-035", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-017", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-036", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-018", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-037", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-019", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-039", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-020", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-040", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "rp-mgr-021", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "perm-041", "role-manager-002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaLamViec_Ma",
                table: "CaLamViec",
                column: "Ma");

            migrationBuilder.CreateIndex(
                name: "IX_ChamCongCheckLog_UserId_NgayLamViec",
                table: "ChamCongCheckLog",
                columns: new[] { "UserId", "NgayLamViec" });

            migrationBuilder.CreateIndex(
                name: "IX_CongDotXuat_CongKyId_NgayLamViec",
                table: "CongDotXuat",
                columns: new[] { "CongKyId", "NgayLamViec" });

            migrationBuilder.CreateIndex(
                name: "IX_CongDotXuat_UserId_NgayLamViec",
                table: "CongDotXuat",
                columns: new[] { "UserId", "NgayLamViec" });

            migrationBuilder.CreateIndex(
                name: "IX_CongKy_DuyetBoiId",
                table: "CongKy",
                column: "DuyetBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongKy_NamId",
                table: "CongKy",
                column: "NamId");

            migrationBuilder.CreateIndex(
                name: "IX_CongKy_TaoBoiId",
                table: "CongKy",
                column: "TaoBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongKy_XemXetBoiId",
                table: "CongKy",
                column: "XemXetBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_DonViChamCongId",
                table: "CongNam",
                column: "DonViChamCongId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_DuyetBoiId",
                table: "CongNam",
                column: "DuyetBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_NamId",
                table: "CongNam",
                column: "NamId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_NhanVienId",
                table: "CongNam",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_TaoBoiId",
                table: "CongNam",
                column: "TaoBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNam_XemXetBoiId",
                table: "CongNam",
                column: "XemXetBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNhat_CaLamViecId",
                table: "CongNhat",
                column: "CaLamViecId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNhat_CapNhatBoiId",
                table: "CongNhat",
                column: "CapNhatBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNhat_CongKyId",
                table: "CongNhat",
                column: "CongKyId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNhat_TaoBoiId",
                table: "CongNhat",
                column: "TaoBoiId");

            migrationBuilder.CreateIndex(
                name: "IX_CongNhat_UserId_NgayLamViec",
                table: "CongNhat",
                columns: new[] { "UserId", "NgayLamViec" });

            migrationBuilder.CreateIndex(
                name: "IX_Nam_Nam",
                table: "Nam",
                column: "Nam");

            migrationBuilder.CreateIndex(
                name: "IX_NhanSuChamCong_PhongBanId_UserId",
                table: "NhanSuChamCong",
                columns: new[] { "PhongBanId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_NhanSuChamCong_UserId",
                table: "NhanSuChamCong",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanSuPhongKy_NhanSuId",
                table: "NhanSuPhongKy",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_NhanSuPhongKy_PhongKyId_NhanSuId",
                table: "NhanSuPhongKy",
                columns: new[] { "PhongKyId", "NhanSuId" });

            migrationBuilder.CreateIndex(
                name: "IX_Permission_Code",
                table: "Permission",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhongBan_ParentId",
                table: "PhongBan",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_PhongKy_CongKyId_PhongBanId",
                table: "PhongKy",
                columns: new[] { "CongKyId", "PhongBanId" });

            migrationBuilder.CreateIndex(
                name: "IX_PhongKy_NguoiPhuTrachId",
                table: "PhongKy",
                column: "NguoiPhuTrachId");

            migrationBuilder.CreateIndex(
                name: "IX_PhongKy_PhongBanId",
                table: "PhongKy",
                column: "PhongBanId");

            migrationBuilder.CreateIndex(
                name: "IX_Role_Name",
                table: "Role",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_PermissionId",
                table: "RolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_RoleId_PermissionId",
                table: "RolePermission",
                columns: new[] { "RoleId", "PermissionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ThoiGianTrongCa_CaLamViecId",
                table: "ThoiGianTrongCa",
                column: "CaLamViecId");

            migrationBuilder.CreateIndex(
                name: "IX_User_ChucVuId",
                table: "User",
                column: "ChucVuId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_User_Username",
                table: "User",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPhongBan_PhongBanId",
                table: "UserPhongBan",
                column: "PhongBanId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPhongBan_UserId_PhongBanId",
                table: "UserPhongBan",
                columns: new[] { "UserId", "PhongBanId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_UserId_RoleId",
                table: "UserRole",
                columns: new[] { "UserId", "RoleId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChamCongCheckLog");

            migrationBuilder.DropTable(
                name: "CongDotXuat");

            migrationBuilder.DropTable(
                name: "CongNam");

            migrationBuilder.DropTable(
                name: "CongNhat");

            migrationBuilder.DropTable(
                name: "NhanSuChamCong");

            migrationBuilder.DropTable(
                name: "NhanSuPhongKy");

            migrationBuilder.DropTable(
                name: "RolePermission");

            migrationBuilder.DropTable(
                name: "ThoiGianTrongCa");

            migrationBuilder.DropTable(
                name: "UserPhongBan");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "PhongKy");

            migrationBuilder.DropTable(
                name: "Permission");

            migrationBuilder.DropTable(
                name: "CaLamViec");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "CongKy");

            migrationBuilder.DropTable(
                name: "PhongBan");

            migrationBuilder.DropTable(
                name: "Nam");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "ChucVu");
        }
    }
}
