using Dapper;
using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Infrastructure.DbConnection;

namespace Shared.Middleware.JWTMiddleware.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly DapperContext _dbConnectionFactory;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AuthorizationService> _logger;

        public AuthorizationService(
            DapperContext dbConnectionFactory,
            IMemoryCache cache,
            ILogger<AuthorizationService> logger)
        {
            _dbConnectionFactory = dbConnectionFactory;
            _cache = cache;
            _logger = logger;
        }

        public async Task<bool> HasPermissionAsync(Guid userId, string permission)
        {
            var permissions = await GetUserPermissionsAsync(userId);
            return permissions.Contains(permission);
        }

        public async Task<bool> HasRoleAsync(Guid userId, string role)
        {
            var roles = await GetUserRolesAsync(userId);
            return roles.Contains(role);
        }

        public async Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId)
        {
            var cacheKey = $"user_permissions_{userId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cachedPermissions))
            {
                return cachedPermissions ?? Enumerable.Empty<string>();
            }

            const string sql = @"
                SELECT DISTINCT p.code
                FROM manage_users.users u
                JOIN manage_users.user_roles ur ON u.id = ur.user_id
                JOIN manage_users.role_permissions rp ON ur.role_id = rp.role_id
                JOIN manage_users.permissions p ON rp.permission_id = p.id
                WHERE u.id = @UserId AND u.is_active = true AND ur.is_active = true";

            try
            {
                using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
                var permissions = await connection.QueryAsync<string>(sql, new { UserId = userId });

                var permissionList = permissions.ToList();
                _cache.Set(cacheKey, permissionList, TimeSpan.FromMinutes(15));

                return permissionList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving permissions for user {UserId}", userId);
                return Enumerable.Empty<string>();
            }
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(Guid userId)
        {
            var cacheKey = $"user_roles_{userId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cachedRoles))
            {
                return cachedRoles ?? Enumerable.Empty<string>();
            }

            const string sql = @"
                SELECT DISTINCT r.code
                FROM manage_users.users u
                JOIN manage_users.user_roles ur ON u.id = ur.user_id
                JOIN manage_users.roles r ON ur.role_id = r.id
                WHERE u.id = @UserId AND u.is_active = true AND ur.is_active = true AND r.is_active = true";

            try
            {
                using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
                var roles = await connection.QueryAsync<string>(sql, new { UserId = userId });

                var roleList = roles.ToList();
                _cache.Set(cacheKey, roleList, TimeSpan.FromMinutes(15));

                return roleList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles for user {UserId}", userId);
                return Enumerable.Empty<string>();
            }
        }
    }
}
