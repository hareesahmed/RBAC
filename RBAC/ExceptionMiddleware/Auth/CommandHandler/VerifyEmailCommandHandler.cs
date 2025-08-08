using AuthenticationMiddleware.Services;
using JWTMiddleware.Auth.Command;
using MediatR;

namespace JWTMiddleware.Auth.CommandHandler
{
    public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, bool>
    {
        private readonly IAuthorizationService _authorizationService;
        private readonly IJwtService _jwtService;

        public VerifyEmailCommandHandler(IAuthorizationService authorizationService, IJwtService jwtService)
        {
            _authorizationService = authorizationService;
            _jwtService = jwtService;
        }

        public async Task<bool> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
        {
            var userId = _jwtService.ValidateEmailVerificationToken(request.Token);
            if (userId == null) return false;

            await _authorizationService.UpdateUserVerificationStatusAsync(userId.Value);
            return true;
        }
    }
}
