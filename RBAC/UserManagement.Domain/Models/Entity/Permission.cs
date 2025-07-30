using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Permission : AuditableEntity
    {

        [Required(ErrorMessage = "Resource ID is required")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Permission name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Permission code is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission code must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Z0-9._]+$", ErrorMessage = "Permission code must contain only uppercase letters, numbers, dots, and underscores")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Action is required")]
        [StringLength(50, ErrorMessage = "Action cannot exceed 50 characters")]
        [RegularExpression(@"^(CREATE|READ|UPDATE|DELETE|EXECUTE|MANAGE)$", ErrorMessage = "Action must be CREATE, READ, UPDATE, DELETE, EXECUTE, or MANAGE")]
        public string Action { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsSystemPermission { get; set; } = false;
        public bool IsActive { get; set; }=true;

        // Navigation properties
        [JsonIgnore]
        public Screen? Resource { get; set; }

        [JsonIgnore]
        public List<RolePermission> RolePermissions { get; set; } = new();
    }
}
