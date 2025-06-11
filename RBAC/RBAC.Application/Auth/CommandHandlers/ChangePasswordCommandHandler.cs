using Dapper;
using MediatR;
using UserManagement.Application.Auth.Commands;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Unit>
    {
        private readonly IAuthRepository _userRepository;

        public ChangePasswordCommandHandler(IAuthRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetUserByIdAsync(Guid.Parse(request.UserId));

            if (user == null)
                throw new UnauthorizedAccessException("User not found");

            if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, user.Value.PasswordHash))
                throw new UnauthorizedAccessException("Old password is incorrect");

            string newHashed = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepository.UpdatePasswordAsync(user.Value.Id, newHashed);

            return Unit.Value;
        }
    }
}
