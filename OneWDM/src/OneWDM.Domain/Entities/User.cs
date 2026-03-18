using System.ComponentModel.DataAnnotations;
using OneWDM.Domain.Common;

namespace OneWDM.Domain.Entities;

public class User : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Ma { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [Required]
    [StringLength(100)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(100)]
    public string PasswordHash_SHA { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(36)]
    public string? ChucVuId { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation
    public virtual ChucVu? ChucVu { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<UserPhongBan> UserPhongBans { get; set; } = new List<UserPhongBan>();
}
