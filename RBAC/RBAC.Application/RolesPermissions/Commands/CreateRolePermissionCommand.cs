using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.RolesPermissions.Commands
{
    public class CreateRolePermissionCommand : IRequest<Guid>
    {
        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }
        public Guid? GrantedBy { get; set; }
    }

}
