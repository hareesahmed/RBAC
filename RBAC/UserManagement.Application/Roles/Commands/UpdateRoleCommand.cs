using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Commands
{
    public class UpdateRoleCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        [Required(ErrorMessage = "Organization ID is required")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters")]
        public  string Name { get; set; }

        [Required(ErrorMessage = "Role code is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Role code must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Role code must contain only uppercase letters, numbers, and underscores")]
        public  string Code { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [StringLength(20)]
        public string RoleType { get; set; } = "custom";

        public bool IsActive { get; set; } = true;
        public bool IsSystemRole { get; set; } = false;
        public int? ParentRoleId { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
