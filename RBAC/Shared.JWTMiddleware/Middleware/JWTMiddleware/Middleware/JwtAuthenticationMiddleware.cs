using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Middleware.JWTMiddleware.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Middleware.JWTMiddleware.Middleware
{
    public class JwtAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IJwtService _jwtService;
        private readonly ILogger<JwtAuthenticationMiddleware> _logger;

        public JwtAuthenticationMiddleware(
            RequestDelegate next,
            IJwtService jwtService,
            ILogger<JwtAuthenticationMiddleware> logger)
        {
            _next = next;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                var token = ExtractTokenFromHeader(context);

                if (!string.IsNullOrEmpty(token))
                {
                    var principal = _jwtService.GetPrincipalFromExpiredToken(token);

                    if (principal != null && _jwtService.ValidateToken(token))
                    {
                        context.User = principal;
                        _logger.LogDebug("User authenticated: {Username}",
                            principal.FindFirst(ClaimTypes.Name)?.Value);
                    }
                    else
                    {
                        _logger.LogWarning("Invalid token provided from IP: {IP}",
                            context.Connection.RemoteIpAddress);
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in JWT authentication middleware");
                await _next(context);
            }
        }

        private static string? ExtractTokenFromHeader(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return authHeader["Bearer ".Length..].Trim();
            }

            return null;
        }
    }
}
