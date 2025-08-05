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
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string AvatarUrl { get; set; }
        public int? UpdatedBy { get; set; }
        public string Preferences { get; set; }
    }

}
