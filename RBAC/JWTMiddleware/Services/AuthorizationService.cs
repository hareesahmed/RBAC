using Dapper;
using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Requests;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly DapperContext Dappercontext;
        private readonly IDbConnection _db;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AuthorizationService> _logger;

        public AuthorizationService(
            DapperContext dbConnectionFactory,
            IMemoryCache cache,
            ILogger<AuthorizationService> logger,
            IDbConnection db)
        {
            Dappercontext = dbConnectionFactory;
            _cache = cache;
            _logger = logger;
            _db = db;
        }
        private IDbConnection CreateConnection()
        {
            return Dappercontext.CreateConnection();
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
                using var connection = await Dappercontext.GetOpenConnectionAsync();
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
                using var connection = await Dappercontext.GetOpenConnectionAsync();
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
        public async Task<User> GetUserByIdAsync(Guid UserId)
        {
            string sql = "SELECT username,password_hash,id FROM manage_users.users WHERE id = @Id";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { Id = UserId });
        }

        public async Task UpdatePasswordAsync(Guid userId, string newPasswordHash)
        {
            string sql = "UPDATE manage_users.users SET password_hash = @PasswordHash, updated_at = NOW(),password_changed_at=NOW() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { PasswordHash = newPasswordHash, Id = userId });
        }

        public async Task<Guid> RegisterUserAsync(User user)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(user.password_hash);

            const string sql = @"
            SELECT manage_users.register_user(
                @Organization_Id,
                @Username,
                @Email,
                @PasswordHash,
                @FirstName,
                @LastName,
                @Phone,
                @AvatarUrl,
                @CreatedBy
            );";

            return await _db.ExecuteScalarAsync<Guid>(sql, new
            {
                user.organization_id,
                user.Username,
                user.Email,
                PasswordHash = hash,
                user.FirstName,
                user.LastName,
                user.Phone,
                user.AvatarUrl,
                user.CreatedBy
            });
        }

        public async Task UpdateUserVerificationStatusAsync(Guid userId)
        {
            string sql = "UPDATE manage_users.users SET is_verified = true, updated_at = NOW() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = userId });
        }
        public async Task<User> GetUserByUsernameAsync(string username)
        {
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM manage_users.users WHERE username = @Username",
                new { Username = username });
        }

        public async Task<UserDto> ValidateUserAsync(string username, string password, string role)
        {
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<UserDto>(
                "SELECT * FROM manage_users.sp_validate_user(@Username, @Password, @Role)",
                new { Username = username, Password = password, Role = role });
        }

        public async Task UpdateFailedLoginAsync(Guid userId, int attempts, DateTime? lockUntil)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE manage_users.users 
              SET failed_login_attempts = @Attempts, locked_until = @LockUntil, updated_at = @Now 
              WHERE id = @UserId",
                new
                {
                    Attempts = attempts,
                    LockUntil = lockUntil,
                    Now = DateTime.UtcNow,
                    UserId = userId
                });
        }

        public async Task ResetFailedLoginAsync(Guid userId)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE manage_users.users 
              SET failed_login_attempts = 0, locked_until = NULL, 
                  last_login_at = @Now, updated_at = @Now, updated_by = @UserId 
              WHERE id = @UserId",
                new
                {
                    Now = DateTime.UtcNow,
                    UserId = userId
                });
        }
        public async Task<Guid> CreateUserSessionAsync(Guid userId, string sessionToken, string? refreshToken)
        {
            using var connection = CreateConnection();
            var sessionId = Guid.NewGuid();
            var now = DateTime.UtcNow;
            var expiresAt = now.AddHours(1); // adjust as needed

            var insertQuery = @"
        INSERT INTO manage_users.user_sessions (
            id, user_id, session_token, refresh_token, ip_address,
            user_agent, is_active, expires_at, created_at, last_accessed_at
        ) VALUES (
            @Id, @UserId, @SessionToken, @RefreshToken, null,
            @UserAgent, true, @ExpiresAt, @CreatedAt, @LastAccessedAt
        )";

            await connection.ExecuteAsync(insertQuery, new
            {
                Id = sessionId,
                UserId = userId,
                SessionToken = sessionToken,
                UserAgent = "unknown",
                ExpiresAt = expiresAt,
                CreatedAt = now,
                LastAccessedAt = now,
                RefreshToken = refreshToken
            });
            return sessionId;
        }

        public async Task<bool> RbacAuditlog(Guid OrgainzationId, Guid UserId, string Action, Guid sessionId)
        {

            using var connection = CreateConnection();
            var query = @"
        INSERT INTO manage_users.rbac_audit_log (
            organization_id, 
            user_id, 
            action, 
            resource_type, 
            resource_id, 
            session_id, 
            created_at
        )
        VALUES (
            @OrganizationId, 
            @UserId, 
            @Action, 
            @ResourceType, 
            @ResourceId, 
            @SessionId, 
            @CreatedAt
        );";

            var parameters = new
            {
                OrganizationId = OrgainzationId,
                UserId,
                Action,
                ResourceType = "SomeResource",
                ResourceId = Guid.NewGuid(),
                SessionId = sessionId,
                CreatedAt = DateTime.UtcNow
            };

            var rowsAffected = await connection.ExecuteAsync(query, parameters);
            return rowsAffected > 0;
        }

        public async Task<UserSession?> GetUserSessionAsync(Guid userId, string accessToken, string refreshToken)
        {
            var sql = @"
                SELECT 
                    id,
                    user_id AS UserId,
                    session_token AS SessionToken,
                    refresh_token AS RefreshToken,
                    is_active AS IsActive,
                    expires_at AS ExpiresAt
                FROM manage_users.user_sessions
                WHERE user_id = @UserId
                  AND session_token = @SessionToken
                  AND refresh_token = @RefreshToken
                  AND is_active = true
                LIMIT 1;";

            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<UserSession>(sql, new
            {
                UserId = userId,
                SessionToken = accessToken,
                RefreshToken = refreshToken
            });
        }
        public async Task<User> GetActiveUserByUsernameAsync(Guid userId)
        {
            string sql = "SELECT username,password_hash,id FROM manage_users.users WHERE id = @UserId";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { UserId = userId });
        }
    }
}
