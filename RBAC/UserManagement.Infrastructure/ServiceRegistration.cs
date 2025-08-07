using Microsoft.Extensions.DependencyInjection;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.IRepository.Auth;
using UserManagement.Infrastructure.Repository.Auth;
using UserManagement.Infrastructure.Repository.MenuItems;
using UserManagement.Infrastructure.Repository.NavigationMenus;
using UserManagement.Infrastructure.Repository.Organizations;
using UserManagement.Infrastructure.Repository.Permissions;
using UserManagement.Infrastructure.Repository.Resources;
using UserManagement.Infrastructure.Repository.Roles;
using UserManagement.Infrastructure.Repository.UserRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Infrastructure.Repository.Microservices;
using UserManagement.Infrastructure.Repository.RolesPermissions;
using UserManagement.Infrastructure.Repository.Users;
using UserManagement.Domain.IRepository;
using UserManagement.Infrastructure.Repository;
using UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services;

namespace UserManagement.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IMenuItemRepository, MenuItemRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IResourcesRepository, ResourcesRepository>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IMicroserviceRepository, MicroserviceRepository>();
            services.AddScoped<INavigationMenuRepository, NavigationMenuRepository>();
            services.AddScoped<IScreenRepository, ScreenRepository>();
            services.AddScoped<IScreenActionRepository, ScreenActionRepository>();
            services.AddSingleton<DapperContext>();
        }
    }
}
