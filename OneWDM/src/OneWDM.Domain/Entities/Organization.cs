using System.ComponentModel.DataAnnotations;
using OneWDM.Domain.Common;

namespace OneWDM.Domain.Entities;

public class ChucVu : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string Ma { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Ten { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

public class PhongBan : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string Ma { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Ten { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [StringLength(36)]
    public string? ParentId { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual PhongBan? Parent { get; set; }
    public virtual ICollection<PhongBan> Children { get; set; } = new List<PhongBan>();
    public virtual ICollection<UserPhongBan> UserPhongBans { get; set; } = new List<UserPhongBan>();
    public virtual ICollection<PhongKy> PhongKys { get; set; } = new List<PhongKy>();
}

public class UserPhongBan : BaseEntity
{
    [Required]
    [StringLength(36)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(36)]
    public string PhongBanId { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; } = DateTime.Now;
    public DateTime? RemovedAt { get; set; }
    public bool IsActive { get; set; } = true;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    public virtual User? User { get; set; }
    public virtual PhongBan? PhongBan { get; set; }
}

public class NhanSuChamCong : BaseEntity
{
    [Required]
    [StringLength(36)]
    public string PhongBanId { get; set; } = string.Empty;

    [Required]
    [StringLength(36)]
    public string UserId { get; set; } = string.Empty;

    public virtual PhongBan? PhongBan { get; set; }
    public virtual User? User { get; set; }
}
