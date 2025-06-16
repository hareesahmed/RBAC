using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.RolesPermissions.Queries
{
    public class GetRolePermissionsByRoleIdQuery : IRequest<IEnumerable<RolePermission>>
    {
        public Guid RoleId { get; set; }

        public GetRolePermissionsByRoleIdQuery(Guid roleId)
        {
            RoleId = roleId;
        }
    }

}
