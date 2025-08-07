using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.Command;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.CommandHandler
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Unit>
    {
        private readonly IAuthorizationService _userRepository;

        public ChangePasswordCommandHandler(IAuthorizationService userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetActiveUserByUsernameAsync(request.UserId);

            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.password_hash))
                throw new UnauthorizedAccessException("Old password is incorrect");

            string newHashed = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepository.UpdatePasswordAsync(user.id, newHashed);

            return Unit.Value;
        }
    }
}
