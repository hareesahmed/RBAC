using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.UserRoles.Commands
{
    public class CreateUserRoleCommand : IRequest<ResponseEntity<Guid>>
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public DateTime AssignedAt { get; set; }
        public int? AssignedBy { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string AssignmentContext { get; set; } = "{}";
    }
}
