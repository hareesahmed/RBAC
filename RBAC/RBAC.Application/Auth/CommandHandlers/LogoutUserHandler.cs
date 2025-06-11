using MediatR;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.Models.Common;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class LogoutUserHandler : IRequestHandler<LogoutUserCommand, ResponseEntity<string>>
    {
        private readonly IAuthRepository _authRepository;

        public LogoutUserHandler(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<ResponseEntity<string>> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _authRepository.InvalidateSessionAsync(request.SessionToken);

            if (!result)
            {
                return new ResponseEntity<string>
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "Session not found or already invalidated."
                };
            }

            return new ResponseEntity<string>
            {
                Success = true,
                StatusCode = 200,
                Message = "Logout successful."
            };
        }
    }

}
