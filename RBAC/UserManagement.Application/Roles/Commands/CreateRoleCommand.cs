using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Commands
{
    public class CreateRoleCommand : IRequest<ResponseEntity<Guid>>
    {
        public int OrganizationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string RoleType { get; set; } = "custom";
        public bool IsActive { get; set; } = true;
        public bool IsSystemRole { get; set; } = false;
        public int? ParentRoleId { get; set; }
        public int? CreatedBy { get; set; }
    }
}
