using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Permissions.Commands
{
    public class UpdatePermissionCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int ResourceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsSystemPermission { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }
}
