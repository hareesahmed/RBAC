
using Microsoft.AspNetCore.Builder;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Middleware
{
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }

}