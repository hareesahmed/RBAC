using MediatR;

namespace JWTMiddleware.Auth.Command
{
    public class VerifyEmailCommand : IRequest<bool>
    {
        public string Token { get; set; } = string.Empty;
    }
}
