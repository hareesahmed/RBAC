using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Role
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Organization ID is required")]
        public Guid OrganizationId { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role code is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Role code must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Role code must contain only uppercase letters, numbers, and underscores")]
        public string Code { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^(system|custom|department|project)$", ErrorMessage = "Role type must be system, custom, department, or project")]
        public string RoleType { get; set; } = "custom";

        public bool IsActive { get; set; } = true;
        public bool IsSystemRole { get; set; } = false;
        public Guid? ParentRoleId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? Deleted_At { get; set; }
        //// Navigation properties
        //public List<RolePermission> RolePermissions { get; set; } = new();
        //public List<UserRole> UserRoles { get; set; } = new();
    }
}
