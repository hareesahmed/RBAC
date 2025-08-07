using MediatR;
using System.ComponentModel.DataAnnotations;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.Command
{
    public class LoginUserCommand : IRequest<ResponseEntity<LoginResponse>>
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string SelectedRole { get; set; } = string.Empty;
    }
}
