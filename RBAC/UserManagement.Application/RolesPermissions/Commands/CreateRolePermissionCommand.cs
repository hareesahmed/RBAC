using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.RolesPermissions.Commands
{
    public class CreateRolePermissionCommand : IRequest<ResponseEntity<Guid>>
    {
        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public int PermissionId { get; set; }

        public int? GrantedBy { get; set; }
    }

}
