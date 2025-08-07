using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Middleware
{
    public class JwtAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<JwtAuthenticationMiddleware> _logger;

        public JwtAuthenticationMiddleware(
            RequestDelegate next,
            ILogger<JwtAuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                var token = ExtractTokenFromHeader(context);

                if (!string.IsNullOrEmpty(token))
                {
                    // ✅ Resolve scoped service within InvokeAsync
                    var jwtService = context.RequestServices.GetRequiredService<IJwtService>();

                    var principal = jwtService.GetPrincipalFromExpiredToken(token);

                    if (principal != null && jwtService.ValidateToken(token))
                    {
                        context.User = principal;
                        _logger.LogDebug("User authenticated: {Username}",
                            principal.FindFirst(ClaimTypes.Name)?.Value);
                    }
                    else
                    {
                        _logger.LogWarning("Invalid token from IP: {IP}", context.Connection.RemoteIpAddress);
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
            return authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authHeader["Bearer ".Length..].Trim()
                : null;
        }
    }
}
