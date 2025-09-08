using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Permissions.Commands
{

    public class CreatePermissionCommand : IRequest<ResponseEntity<Guid>>
    {
        public int ResourceId { get; set; }
        public required  string Name { get; set; } 
        public required string Code { get; set; }
        public required string Action { get; set; } 
        public string? Description { get; set; }
        public bool IsSystemPermission { get; set; } = false;
    }
}
