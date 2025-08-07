using AuthenticationMiddleware.Services;
using JWTMiddleware.Auth.Command;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JWTMiddleware.Auth.CommandHandler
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

            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Old password is incorrect");

            string newHashed = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepository.UpdatePasswordAsync(user.ExtId, newHashed);

            return Unit.Value;
        }
    }
}
