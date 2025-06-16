using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Group
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Organization ID is required")]
        public Guid OrganizationId { get; set; }

        [Required(ErrorMessage = "Group name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Group name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Group code is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Group code must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Group code must contain only uppercase letters, numbers, and underscores")]
        public string Code { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^(department|team|project|division)$", ErrorMessage = "Group type must be department, team, project, or division")]
        public string GroupType { get; set; } = "department";

        public Guid? ParentGroupId { get; set; }
        public Guid? ManagerUserId { get; set; }
        public bool IsActive { get; set; } = true;

        [Required]
        public string Metadata { get; set; } = "{}";

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
    }
}
