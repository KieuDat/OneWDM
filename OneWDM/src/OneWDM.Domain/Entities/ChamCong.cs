using System.ComponentModel.DataAnnotations;
using OneWDM.Domain.Common;

namespace OneWDM.Domain.Entities;

public class DM_Nam : BaseEntity
{
    public int Nam { get; set; }
    [StringLength(200)]
    public string? GhiChu { get; set; }
    public bool IsActive { get; set; } = true;
    public virtual ICollection<CongNam> CongNams { get; set; } = new List<CongNam>();
    public virtual ICollection<CongKy> CongKys { get; set; } = new List<CongKy>();
}

public class CaLamViec : BaseEntity
{
    [Required][StringLength(50)]
    public string Ma { get; set; } = string.Empty;
    [StringLength(100)]
    public string? Ten { get; set; }
    [StringLength(20)]
    public string? MauHienThi { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }
    public bool IsActive { get; set; } = true;
    public virtual ICollection<ThoiGianTrongCa> ThoiGianTrongCa { get; set; } = new List<ThoiGianTrongCa>();
    public virtual ICollection<CongNhat> CongNhat { get; set; } = new List<CongNhat>();
}

public class ThoiGianTrongCa : BaseEntity
{
    [Required][StringLength(36)]
    public string CaLamViecId { get; set; } = string.Empty;
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }
    public virtual CaLamViec? CaLamViec { get; set; }
}

public class CongNam : BaseEntity
{
    [Required][StringLength(36)]
    public string NamId { get; set; } = string.Empty;
    [StringLength(36)]
    public string? NhanVienId { get; set; }
    [StringLength(36)]
    public string? DonViChamCongId { get; set; }
    public decimal SoCong { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = "ChuaChot";
    [Required][StringLength(36)]
    public string TaoBoiId { get; set; } = string.Empty;
    [StringLength(36)]
    public string? XemXetBoiId { get; set; }
    public DateTime? XemXetVao { get; set; }
    [StringLength(36)]
    public string? DuyetBoiId { get; set; }
    public DateTime? DuyetVao { get; set; }

    public virtual DM_Nam? Nam { get; set; }
    public virtual User? NhanVien { get; set; }
    public virtual PhongBan? DonViChamCong { get; set; }
    public virtual User? TaoBoi { get; set; }
    public virtual User? XemXetBoi { get; set; }
    public virtual User? DuyetBoi { get; set; }
}

public class CongKy : BaseEntity
{
    [Required][StringLength(36)]
    public string NamId { get; set; } = string.Empty;
    [StringLength(200)]
    public string? Ten { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly DenNgay { get; set; }
    public decimal SoCong { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = "Mo";
    [Required][StringLength(36)]
    public string TaoBoiId { get; set; } = string.Empty;
    [StringLength(36)]
    public string? XemXetBoiId { get; set; }
    public DateTime? XemXetVao { get; set; }
    [StringLength(36)]
    public string? DuyetBoiId { get; set; }
    public DateTime? DuyetVao { get; set; }

    public virtual DM_Nam? Nam { get; set; }
    public virtual User? TaoBoi { get; set; }
    public virtual User? XemXetBoi { get; set; }
    public virtual User? DuyetBoi { get; set; }
    public virtual ICollection<PhongKy> PhongKys { get; set; } = new List<PhongKy>();
    public virtual ICollection<CongNhat> CongNhat { get; set; } = new List<CongNhat>();
    public virtual ICollection<CongDotXuat> CongDotXuat { get; set; } = new List<CongDotXuat>();
}

public class PhongKy : BaseEntity
{
    [Required][StringLength(36)]
    public string CongKyId { get; set; } = string.Empty;
    [Required][StringLength(36)]
    public string PhongBanId { get; set; } = string.Empty;
    [StringLength(36)]
    public string? NguoiPhuTrachId { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }

    public virtual CongKy? CongKy { get; set; }
    public virtual PhongBan? PhongBan { get; set; }
    public virtual User? NguoiPhuTrach { get; set; }
    public virtual ICollection<NhanSuPhongKy> NhanSuPhongKys { get; set; } = new List<NhanSuPhongKy>();
}

public class NhanSuPhongKy : BaseEntity
{
    [Required][StringLength(36)]
    public string PhongKyId { get; set; } = string.Empty;
    [Required][StringLength(36)]
    public string NhanSuId { get; set; } = string.Empty;
    public DateOnly NgayBatDau { get; set; }
    public DateOnly? NgayKetThuc { get; set; }
    [StringLength(200)]
    public string? ChucVu { get; set; }

    public virtual PhongKy? PhongKy { get; set; }
    public virtual User? NhanSu { get; set; }
}

public class CongNhat : BaseEntity
{
    [Required][StringLength(36)]
    public string CongKyId { get; set; } = string.Empty;
    [Required][StringLength(36)]
    public string UserId { get; set; } = string.Empty;
    [StringLength(36)]
    public string PhongBanId { get; set; } = string.Empty;
    public DateOnly NgayLamViec { get; set; }
    [StringLength(36)]
    public string? CaLamViecId { get; set; }
    public decimal SoCong { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }
    public string TrangThai { get; set; } = "CoMat";
    [Required][StringLength(36)]
    public string TaoBoiId { get; set; } = string.Empty;
    [Required][StringLength(36)]
    public string CapNhatBoiId { get; set; } = string.Empty;

    public virtual CongKy? CongKy { get; set; }
    public virtual User? User { get; set; }
    public virtual CaLamViec? CaLamViec { get; set; }
    public virtual User? TaoBoi { get; set; }
    public virtual User? CapNhatBoi { get; set; }
}

public class CongDotXuat : BaseEntity
{
    [Required][StringLength(36)]
    public string CongKyId { get; set; } = string.Empty;
    [Required][StringLength(36)]
    public string UserId { get; set; } = string.Empty;
    public DateOnly NgayLamViec { get; set; }
    public DateTime GioBatDau { get; set; }
    public DateTime GioKetThuc { get; set; }
    public decimal TongGioLam { get; set; }
    [StringLength(500)]
    public string? GhiChu { get; set; }

    public virtual CongKy? CongKy { get; set; }
    public virtual User? User { get; set; }
}

/// <summary>
/// Log kiểm tra giờ làm việc - ánh xạ bảng Log_TimeValidatetion trong DB.
/// RESULT: 0 = Không vi phạm, 1 = Vi phạm
/// </summary>
public class Log_TimeValidatetion : BaseEntity
{
    [Required][StringLength(36)]
    public string UserId { get; set; } = string.Empty;

    [Required][StringLength(255)]
    public string FunctionWPID { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; } = DateTime.Now;

    /// <summary>0: Không vi phạm | 1: Vi phạm</summary>
    public byte Result { get; set; }

    [StringLength(2000)]
    public string? Reason { get; set; }

    [Required][StringLength(255)]
    public string TimeWork { get; set; } = string.Empty;

    [StringLength(36)]
    public string? PhongBanId { get; set; }

    public virtual User? User { get; set; }
    public virtual PhongBan? PhongBan { get; set; }
}

