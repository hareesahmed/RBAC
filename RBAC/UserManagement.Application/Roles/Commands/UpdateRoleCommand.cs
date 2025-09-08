using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Commands
{
    public class UpdateRoleCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int OrganizationId { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string RoleType { get; set; } = "custom";
        public bool IsActive { get; set; } = true;
        public bool IsSystemRole { get; set; } = false;
        public int? ParentRoleId { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
