using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.RolesPermissions.Queries
{
    public record GetRolePermissionsByExtIdQuery : IRequest<ResponseEntity<RolePermission>>
    {
        public Guid ExtId { get; set; }
    }
}
