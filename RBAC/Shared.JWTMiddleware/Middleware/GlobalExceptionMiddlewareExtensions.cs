
using Microsoft.AspNetCore.Builder;

namespace Shared.Middleware.ExceptionMiddleware.GlobalExceptionMiddleware
{
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }

}