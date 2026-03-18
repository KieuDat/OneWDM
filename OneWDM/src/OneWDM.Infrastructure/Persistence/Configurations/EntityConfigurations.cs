using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OneWDM.Domain.Entities;

namespace OneWDM.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("User");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Username).IsUnique();
        entity.HasIndex(e => e.Email);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Ma).HasMaxLength(50);
        entity.Property(e => e.Email).HasMaxLength(100);
        entity.Property(e => e.PasswordHash).HasMaxLength(100);
        entity.Property(e => e.PasswordHash_SHA).HasMaxLength(100);
        entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
        entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        entity.Property(e => e.Address).HasMaxLength(200);
        entity.Property(e => e.ChucVuId).HasMaxLength(36);
        entity.HasOne(e => e.ChucVu).WithMany(c => c.Users).HasForeignKey(e => e.ChucVuId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ChucVuConfiguration : IEntityTypeConfiguration<ChucVu>
{
    public void Configure(EntityTypeBuilder<ChucVu> entity)
    {
        entity.ToTable("ChucVu");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Ma).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Ten).IsRequired().HasMaxLength(100);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
    }
}

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> entity)
    {
        entity.ToTable("Role");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Name);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(200);
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> entity)
    {
        entity.ToTable("UserRole");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.UserId, e.RoleId });
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.RoleId).IsRequired().HasMaxLength(36);
        entity.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> entity)
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Code).IsUnique();
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Code).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.Group).HasMaxLength(50);
    }
}

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> entity)
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.RoleId, e.PermissionId });
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.RoleId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.PermissionId).IsRequired().HasMaxLength(36);
        entity.HasOne(rp => rp.Role).WithMany(r => r.RolePermissions).HasForeignKey(rp => rp.RoleId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(rp => rp.Permission).WithMany(p => p.RolePermissions).HasForeignKey(rp => rp.PermissionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class PhongBanConfiguration : IEntityTypeConfiguration<PhongBan>
{
    public void Configure(EntityTypeBuilder<PhongBan> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Ma).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Ten).IsRequired().HasMaxLength(200);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.Property(e => e.ParentId).HasMaxLength(36);
        entity.HasOne(e => e.Parent).WithMany(e => e.Children).HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class UserPhongBanConfiguration : IEntityTypeConfiguration<UserPhongBan>
{
    public void Configure(EntityTypeBuilder<UserPhongBan> entity)
    {
        entity.ToTable("UserPhongBan");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.UserId, e.PhongBanId });
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.PhongBanId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.HasOne(upb => upb.User).WithMany(u => u.UserPhongBans).HasForeignKey(upb => upb.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(upb => upb.PhongBan).WithMany(pb => pb.UserPhongBans).HasForeignKey(upb => upb.PhongBanId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class NhanSuChamCongConfiguration : IEntityTypeConfiguration<NhanSuChamCong>
{
    public void Configure(EntityTypeBuilder<NhanSuChamCong> entity)
    {
        entity.ToTable("NhanSuChamCong");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.PhongBanId, e.UserId });
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.PhongBanId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36);
        entity.HasOne(e => e.PhongBan).WithMany().HasForeignKey(e => e.PhongBanId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class CaLamViecConfiguration : IEntityTypeConfiguration<CaLamViec>
{
    public void Configure(EntityTypeBuilder<CaLamViec> entity)
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Ma);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.Ma).IsRequired().HasMaxLength(50);
        entity.Property(e => e.Ten).HasMaxLength(100);
        entity.Property(e => e.MauHienThi).HasMaxLength(20);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
    }
}

public class ThoiGianTrongCaConfiguration : IEntityTypeConfiguration<ThoiGianTrongCa>
{
    public void Configure(EntityTypeBuilder<ThoiGianTrongCa> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.CaLamViecId).HasMaxLength(36);
        entity.HasOne(e => e.CaLamViec).WithMany(c => c.ThoiGianTrongCa).HasForeignKey(e => e.CaLamViecId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class DM_NamConfiguration : IEntityTypeConfiguration<DM_Nam>
{
    public void Configure(EntityTypeBuilder<DM_Nam> entity)
    {
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.Nam);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(200);
    }
}

public class CongNamConfiguration : IEntityTypeConfiguration<CongNam>
{
    public void Configure(EntityTypeBuilder<CongNam> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.Property(e => e.SoCong).HasPrecision(18, 2);
        entity.Property(e => e.NamId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.NhanVienId).HasMaxLength(36);
        entity.Property(e => e.DonViChamCongId).HasMaxLength(36);
        entity.Property(e => e.TaoBoiId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.XemXetBoiId).HasMaxLength(36);
        entity.Property(e => e.DuyetBoiId).HasMaxLength(36);
        entity.HasOne(e => e.Nam).WithMany(n => n.CongNams).HasForeignKey(e => e.NamId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.NhanVien).WithMany().HasForeignKey(e => e.NhanVienId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.DonViChamCong).WithMany().HasForeignKey(e => e.DonViChamCongId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TaoBoi).WithMany().HasForeignKey(e => e.TaoBoiId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.XemXetBoi).WithMany().HasForeignKey(e => e.XemXetBoiId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.DuyetBoi).WithMany().HasForeignKey(e => e.DuyetBoiId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CongKyConfiguration : IEntityTypeConfiguration<CongKy>
{
    public void Configure(EntityTypeBuilder<CongKy> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.NamId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.Ten).HasMaxLength(200);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.Property(e => e.SoCong).HasPrecision(18, 2);
        entity.Property(e => e.TaoBoiId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.XemXetBoiId).HasMaxLength(36);
        entity.Property(e => e.DuyetBoiId).HasMaxLength(36);
        entity.HasOne(e => e.Nam).WithMany(n => n.CongKys).HasForeignKey(e => e.NamId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TaoBoi).WithMany().HasForeignKey(e => e.TaoBoiId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.XemXetBoi).WithMany().HasForeignKey(e => e.XemXetBoiId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.DuyetBoi).WithMany().HasForeignKey(e => e.DuyetBoiId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class PhongKyConfiguration : IEntityTypeConfiguration<PhongKy>
{
    public void Configure(EntityTypeBuilder<PhongKy> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.CongKyId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.PhongBanId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.NguoiPhuTrachId).HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.HasIndex(e => new { e.CongKyId, e.PhongBanId });
        entity.HasOne(e => e.CongKy).WithMany(c => c.PhongKys).HasForeignKey(e => e.CongKyId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.PhongBan).WithMany(p => p.PhongKys).HasForeignKey(e => e.PhongBanId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.NguoiPhuTrach).WithMany().HasForeignKey(e => e.NguoiPhuTrachId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class NhanSuPhongKyConfiguration : IEntityTypeConfiguration<NhanSuPhongKy>
{
    public void Configure(EntityTypeBuilder<NhanSuPhongKy> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.PhongKyId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.NhanSuId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.ChucVu).HasMaxLength(200);
        entity.HasIndex(e => new { e.PhongKyId, e.NhanSuId });
        entity.HasOne(e => e.PhongKy).WithMany(pk => pk.NhanSuPhongKys).HasForeignKey(e => e.PhongKyId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.NhanSu).WithMany().HasForeignKey(e => e.NhanSuId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CongNhatConfiguration : IEntityTypeConfiguration<CongNhat>
{
    public void Configure(EntityTypeBuilder<CongNhat> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.Property(e => e.SoCong).HasPrecision(18, 2);
        entity.Property(e => e.CongKyId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.CaLamViecId).HasMaxLength(36);
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.PhongBanId).HasMaxLength(36);
        entity.Property(e => e.TaoBoiId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.CapNhatBoiId).IsRequired().HasMaxLength(36);
        entity.HasIndex(e => new { e.UserId, e.NgayLamViec });
        entity.HasIndex(e => e.CongKyId);
        entity.HasOne(e => e.CongKy).WithMany(c => c.CongNhat).HasForeignKey(e => e.CongKyId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.CaLamViec).WithMany(c => c.CongNhat).HasForeignKey(e => e.CaLamViecId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TaoBoi).WithMany().HasForeignKey(e => e.TaoBoiId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.CapNhatBoi).WithMany().HasForeignKey(e => e.CapNhatBoiId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CongDotXuatConfiguration : IEntityTypeConfiguration<CongDotXuat>
{
    public void Configure(EntityTypeBuilder<CongDotXuat> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36);
        entity.Property(e => e.GhiChu).HasMaxLength(500);
        entity.Property(e => e.TongGioLam).HasPrecision(18, 2);
        entity.Property(e => e.CongKyId).IsRequired().HasMaxLength(36);
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36);
        entity.HasIndex(e => new { e.CongKyId, e.NgayLamViec });
        entity.HasIndex(e => new { e.UserId, e.NgayLamViec });
        entity.HasOne(e => e.CongKy).WithMany(c => c.CongDotXuat).HasForeignKey(e => e.CongKyId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class Log_TimeValidatetionConfiguration : IEntityTypeConfiguration<Log_TimeValidatetion>
{
    public void Configure(EntityTypeBuilder<Log_TimeValidatetion> entity)
    {
        entity.ToTable("Log_TimeValidatetion");

        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(36).HasColumnName("ID");
        entity.Property(e => e.UserId).IsRequired().HasMaxLength(36).HasColumnName("UserId");
        entity.Property(e => e.FunctionWPID).IsRequired().HasMaxLength(255).HasColumnName("FUNCTIONWPID");
        entity.Property(e => e.CreateDate).HasColumnName("CREATEDATE");
        entity.Property(e => e.Result).HasColumnName("RESULT");
        entity.Property(e => e.Reason).HasMaxLength(2000).HasColumnName("REASON");
        entity.Property(e => e.TimeWork).IsRequired().HasMaxLength(255).HasColumnName("TimeWork");
        entity.Property(e => e.PhongBanId).HasMaxLength(36).HasColumnName("PhongBanId");
        entity.HasIndex(e => new { e.UserId, e.CreateDate });
        entity.HasIndex(e => e.FunctionWPID);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.PhongBan).WithMany().HasForeignKey(e => e.PhongBanId).OnDelete(DeleteBehavior.SetNull);
    }
}

