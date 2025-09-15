using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.UserRoles.Commands
{
    public class CreateUserRoleCommand : IRequest<ResponseEntity<Guid>>
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required]
        public DateTime AssignedAt { get; set; }

        public int? AssignedBy { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public string? AssignmentContext { get; set; } = "{}";
    }
}
