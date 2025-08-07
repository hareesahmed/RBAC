using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Middleware
{
    public class PermissionAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PermissionAuthorizationMiddleware> _logger;

        public PermissionAuthorizationMiddleware(
            RequestDelegate next,
            ILogger<PermissionAuthorizationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authorization for certain endpoints
            if (ShouldSkipAuthorization(context))
            {
                await _next(context);
                return;
            }

            // Check if user is authenticated
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                _logger.LogWarning("Unauthorized access attempt to {Path} from IP {IP}",
                    context.Request.Path, context.Connection.RemoteIpAddress);

                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }

            // Get required permission for this endpoint
            var requiredPermission = GetRequiredPermission(context);

            if (!string.IsNullOrEmpty(requiredPermission))
            {
                var userPermissions = context.User.FindAll("permission").Select(c => c.Value);

                if (!userPermissions.Contains(requiredPermission))
                {
                    _logger.LogWarning("User {Username} attempted to access {Path} without required permission {Permission}",
                        context.User.FindFirst(ClaimTypes.Name)?.Value,
                        context.Request.Path,
                        requiredPermission);

                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Forbidden: Insufficient permissions");
                    return;
                }
            }

            await _next(context);
        }

        private static bool ShouldSkipAuthorization(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();

            var skipPaths = new[]
            {
                "/health",
                "/swagger",
                "/api/auth/login",
                "/api/auth/register",
                "/api/auth/refresh",
                "/api/auth/reset-password"
            };

            return skipPaths.Any(skipPath => path?.StartsWith(skipPath) ?? false);
        }

        private static string? GetRequiredPermission(HttpContext context)
        {
            var method = context.Request.Method.ToUpper();
            var path = context.Request.Path.Value?.ToLower();

            // Map HTTP methods and paths to permissions
            return path switch
            {
                var p when p?.Contains("/api/users") == true => method switch
                {
                    "GET" => "USERS.READ",
                    "POST" => "USERS.CREATE",
                    "PUT" => "USERS.UPDATE",
                    "DELETE" => "USERS.DELETE",
                    _ => null
                },
                var p when p?.Contains("/api/roles") == true => method switch
                {
                    "GET" => "ROLES.READ",
                    "POST" => "ROLES.CREATE",
                    "PUT" => "ROLES.UPDATE",
                    "DELETE" => "ROLES.DELETE",
                    _ => null
                },
                var p when p?.Contains("/api/permissions") == true => method switch
                {
                    "GET" => "PERMISSIONS.READ",
                    "POST" => "PERMISSIONS.CREATE",
                    "PUT" => "PERMISSIONS.UPDATE",
                    "DELETE" => "PERMISSIONS.DELETE",
                    _ => null
                },
                var p when p?.Contains("/api/microservice") == true => method switch
                {
                    "GET" => "MICROSERVICES.READ",
                    "POST" => "MICROSERVICES.CREATE",
                    "PUT" => "MICROSERVICES.UPDATE",
                    "DELETE" => "MICROSERVICES.DELETE",
                    _ => null
                },
                var p when p?.Contains("/api/organizations") == true => method switch
                {
                    "GET" => "ORGANIZATIONS.READ",
                    "POST" => "ORGANIZATIONS.CREATE",
                    "PUT" => "ORGANIZATIONS.UPDATE",
                    "DELETE" => "ORGANIZATIONS.DELETE",
                    _ => null
                },
                _ => null
            };
        }
    }
}
