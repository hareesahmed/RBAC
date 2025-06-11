using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Helper;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, LoginResponse>
    {
        
            private readonly IConfiguration _config;

            public RefreshTokenHandler(IConfiguration config)
            {
                _config = config;
            }

            public Task<LoginResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
            {
                var principal = JwtHelper.GetPrincipalFromExpiredToken(request.RefreshToken, _config);
                if (principal == null)
                    throw new SecurityTokenException("Invalid refresh token");

                var username = principal.Identity?.Name;
                var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                var newAccessToken = JwtHelper.GenerateJwt(username!, roleClaim!, _config);

                return Task.FromResult(new LoginResponse
                {
                    Token = newAccessToken,
                    Role = roleClaim!,
                    UserName = username!,
                    UserId = Guid.Empty
                });
            }
        

    }
}
