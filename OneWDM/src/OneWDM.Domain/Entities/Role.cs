using System.ComponentModel.DataAnnotations;
using OneWDM.Domain.Common;

namespace OneWDM.Domain.Entities;

public class Role : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class UserRole : BaseEntity
{
    [Required]
    [StringLength(36)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(36)]
    public string RoleId { get; set; } = string.Empty;

    public virtual User? User { get; set; }
    public virtual Role? Role { get; set; }
}

public class Permission : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? Group { get; set; }

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public class RolePermission : BaseEntity
{
    [Required]
    [StringLength(36)]
    public string RoleId { get; set; } = string.Empty;

    [Required]
    [StringLength(36)]
    public string PermissionId { get; set; } = string.Empty;

    public DateTime AssignedAt { get; set; } = DateTime.Now;

    public virtual Role? Role { get; set; }
    public virtual Permission? Permission { get; set; }
}
