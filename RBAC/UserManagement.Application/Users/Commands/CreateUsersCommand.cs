using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Users.Commands
{
    public class CreateUsersCommand : IRequest<ResponseEntity<Guid>>
    {
        public int OrganizationId { get; set; }
        public  required string Username { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public int? CreatedBy { get; set; } 
        public string? Preferences { get; set; } 


    }

}
