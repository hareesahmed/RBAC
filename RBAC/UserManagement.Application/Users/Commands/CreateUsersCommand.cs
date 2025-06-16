using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace UserManagement.Application.Users.Commands
{
    public class CreateUsersCommand : IRequest<Guid>
    {
        public Guid OrganizationId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // e.g., hashed password
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public Guid CreatedBy { get; set; } // for auditing
        public string Preferences { get; set; } // JSON string or serialized object


    }

}
