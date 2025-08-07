using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.Command;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.CommandHandler
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ResponseEntity<RefreshTokenResponse>>
    {
        private readonly IJwtService _jwtService;
        private readonly IAuthorizationService _authService;
        private readonly ILogger<RefreshTokenCommandHandler> _logger;

        public RefreshTokenCommandHandler(
            IJwtService jwtService,
            IAuthorizationService authService,
            ILogger<RefreshTokenCommandHandler> logger)
        {
            _jwtService = jwtService;
            _authService = authService;
            _logger = logger;
        }

        public async Task<ResponseEntity<RefreshTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.AccessToken) || string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    return new ResponseEntity<RefreshTokenResponse>
                    {
                        StatusCode = 400,
                        Success = false,
                        Message = "Access token and refresh token are required."
                    };
                }

                // 🔓 Extract user info from access token
                var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
                if (principal == null)
                {
                    return new ResponseEntity<RefreshTokenResponse>
                    {
                        StatusCode = 400,
                        Success = false,
                        Message = "Invalid access token."
                    };
                }

                var username = principal.Identity?.Name;
                if (string.IsNullOrWhiteSpace(username))
                {
                    return new ResponseEntity<RefreshTokenResponse>
                    {
                        StatusCode = 400,
                        Success = false,
                        Message = "Invalid token claims."
                    };
                }

                // 🔍 Get user
                var user = await _authService.GetUserByUsernameAsync(username);
                if (user == null || !user.IsActive)
                {
                    return new ResponseEntity<RefreshTokenResponse>
                    {
                        StatusCode = 401,
                        Success = false,
                        Message = "User not found or inactive."
                    };
                }

                // Validate tokens against DB
                var session = await _authService.GetUserSessionAsync(user.id, request.AccessToken, request.RefreshToken);
                if (session == null ||
                    session.SessionToken != request.AccessToken ||
                    session.RefreshToken != request.RefreshToken)
                {
                    return new ResponseEntity<RefreshTokenResponse>
                    {
                        StatusCode = 401,
                        Success = false,
                        Message = "Invalid or expired session tokens."
                    };
                }

                //  Generate new tokens
                var roles = await _authService.GetUserRolesAsync(user.id);
                var permissions = await _authService.GetUserPermissionsAsync(user.id);
                var newAccessToken = _jwtService.GenerateAccessToken(user, roles, permissions);
                var newRefreshToken = _jwtService.GenerateRefreshToken();

                return new ResponseEntity<RefreshTokenResponse>
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Token refreshed successfully.",
                    Result = new RefreshTokenResponse
                    {
                        AccessToken = newAccessToken,
                        RefreshToken = newRefreshToken,
                        TokenType = "Bearer",
                        ExpiresIn = 3600
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during refresh token handling");
                return new ResponseEntity<RefreshTokenResponse>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = "Internal server error"
                };
            }
        }
    }
}
