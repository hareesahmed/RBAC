using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace UserManagement.Application.Roles.Commands
{
    public class CreateRoleCommand : IRequest<Guid>
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string RoleType { get; set; } = "custom";
        public bool IsActive { get; set; } = true;
        public bool IsSystemRole { get; set; } = false;
        public Guid? ParentRoleId { get; set; }
        public Guid? CreatedBy { get; set; }
    }
}
