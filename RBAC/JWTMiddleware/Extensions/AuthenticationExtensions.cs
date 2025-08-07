using AuthenticationMiddleware.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Infrastructure.Repository.Auth;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Middleware;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddCustomAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Bind JWT configuration
            var jwtConfig = new JwtConfiguration();
            configuration.GetSection("Jwt").Bind(jwtConfig);
            services.AddSingleton(jwtConfig);

            // Register JWT service
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAuthorizationService, AuthorizationService>();
            services.AddScoped<IPasswordService, PasswordService>();
            services.AddScoped<IEmailService, EmailService>();

            // Add memory cache for permissions
            services.AddMemoryCache();

            // Configure JWT authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // Set to true in production
                options.SaveToken = true;
                options.TokenValidationParameters = jwtConfig.GetTokenValidationParameters();

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILogger<Program>>();
                        logger.LogError("Authentication failed: {Error}", context.Exception.Message);
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILogger<Program>>();
                        logger.LogDebug("Token validated for user: {User}",
                            context.Principal?.Identity?.Name);
                        return Task.CompletedTask;
                    }
                };
            });

            // Add authorization
            services.AddAuthorization(options =>
            {
                // Define policies
                options.AddPolicy("RequireAdminRole", policy =>
                    policy.RequireRole("ADMIN"));

                options.AddPolicy("RequireUserManagement", policy =>
                    policy.RequireClaim("permission", "USERS.MANAGE"));

                options.AddPolicy("RequireSystemAdmin", policy =>
                    policy.RequireClaim("permission", "SYSTEM.ADMIN"));
            });

            return services;
        }

        public static IApplicationBuilder UseCustomAuthentication(this IApplicationBuilder app)
        {
            app.UseAuthentication(); 
            app.UseMiddleware<PermissionAuthorizationMiddleware>();
            app.UseAuthorization();

            return app;
        }
    }
}
