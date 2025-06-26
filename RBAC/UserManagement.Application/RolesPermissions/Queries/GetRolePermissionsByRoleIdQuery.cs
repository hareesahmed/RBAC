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
        public int RoleId { get; set; }

        public GetRolePermissionsByRoleIdQuery(int roleId)
        {
            RoleId = roleId;
        }
    }

}
