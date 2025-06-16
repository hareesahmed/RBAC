using MediatR;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, bool>
    {
        private readonly IAuthRepository _repo;
        private readonly IJwtService _jwtService;

        public VerifyEmailCommandHandler(IAuthRepository repo, IJwtService jwtService)
        {
            _repo = repo;
            _jwtService = jwtService;
        }

        public async Task<bool> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
        {
            var userId = _jwtService.ValidateEmailVerificationToken(request.Token);
            if (userId == null) return false;

            await _repo.UpdateUserVerificationStatusAsync(userId.Value);
            return true;
        }
    }
}
