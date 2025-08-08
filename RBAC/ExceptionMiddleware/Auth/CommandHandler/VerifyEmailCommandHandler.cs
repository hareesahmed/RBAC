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
    public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, bool>
    {
        private readonly IAuthorizationService _repo;
        private readonly IJwtService _jwtService;

        public VerifyEmailCommandHandler(IAuthorizationService repo, IJwtService jwtService)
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
