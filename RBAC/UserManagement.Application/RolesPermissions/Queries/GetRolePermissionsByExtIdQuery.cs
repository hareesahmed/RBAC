using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.RolesPermissions.Queries
{
    public record GetRolePermissionsByExtIdQuery : IRequest<ResponseEntity<RolePermission>>
    {
        public Guid ExtId { get; set; }
    }
}
