using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
