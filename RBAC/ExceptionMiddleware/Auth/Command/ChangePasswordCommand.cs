using MediatR;
using UserManagement.Domain.Models.Common;

namespace JWTMiddleware.Auth.Command
{
    public class ChangePasswordCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid UserId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
