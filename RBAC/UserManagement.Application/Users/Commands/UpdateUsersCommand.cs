using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Users.Commands
{
    public class UpdateUsersCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public int OrganizationId { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Preferences { get; set; }
    }

}
