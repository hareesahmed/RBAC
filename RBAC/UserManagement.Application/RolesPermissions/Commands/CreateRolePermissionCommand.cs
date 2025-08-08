using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.RolesPermissions.Commands
{
    public class CreateRolePermissionCommand : IRequest<ResponseEntity<Guid>>
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public int? GrantedBy { get; set; }
    }

}
