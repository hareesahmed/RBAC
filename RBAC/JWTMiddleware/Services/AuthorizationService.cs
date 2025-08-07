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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AuthenticationMiddleware.Services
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

        public async Task<IEnumerable<string>> GetUserPermissionsAsync(int roleId, Guid extId)
        {
            var cacheKey = $"user_permissions_{roleId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cachedPermissions))
            {
                return cachedPermissions ?? Enumerable.Empty<string>();
            }

            const string sql = @"
                SELECT DISTINCT p.permission_code
                FROM manage_users.users u
                JOIN manage_users.user_roles ur ON u.id = ur.user_id
                JOIN manage_users.role_permissions rp ON ur.role_id = rp.role_id
                JOIN manage_users.permissions p ON rp.permission_id = p.id
                WHERE u.ext_id = @ExtId AND u.is_active = true AND ur.is_deleted = false";

            try
            {
                using var connection = await Dappercontext.GetOpenConnectionAsync();
                var permissions = await connection.QueryAsync<string>(sql, new { ExtId = extId });

                var permissionList = permissions.ToList();
                _cache.Set(cacheKey, permissionList, TimeSpan.FromMinutes(15));

                return permissionList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving permissions for user {UserId}", extId);
                return Enumerable.Empty<string>();
            }
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(Guid extId)
        {
            var cacheKey = $"user_roles_{extId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<string>? cachedRoles))
            {
                return cachedRoles ?? Enumerable.Empty<string>();
            }

            const string sql = @"
                SELECT DISTINCT r.role_code
                FROM manage_users.users u
                JOIN manage_users.user_roles ur ON u.id = ur.user_id
                JOIN manage_users.roles r ON ur.role_id = r.id
                WHERE u.ext_id = @ExtId AND u.is_active = true AND ur.is_deleted = false AND r.is_active = true";

            try
            {
                using var connection = await Dappercontext.GetOpenConnectionAsync();
                var roles = await connection.QueryAsync<string>(sql, new { ExtId = extId });

                var roleList = roles.ToList();
                _cache.Set(cacheKey, roleList, TimeSpan.FromMinutes(15));

                return roleList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles for user {UserId}", extId);
                return Enumerable.Empty<string>();
            }
        }
        public async Task<User> GetUserByIdAsync(Guid extId)
        {
            string sql = "SELECT username,password_hash,id FROM manage_users.users WHERE ext_id = @ExtId";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { ExtId = extId });
        }

        public async Task UpdatePasswordAsync(Guid extId, string newPasswordHash)
        {
            string sql = "UPDATE manage_users.users SET password_hash = @PasswordHash, updated_at = NOW(),password_changed_at=NOW() WHERE ext_id = @ExtId";
            await _db.ExecuteAsync(sql, new { PasswordHash = newPasswordHash, ExtId = extId });
        }

        public async Task<int> RegisterUserAsync(User user)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            const string sql = @"
            INSERT INTO manage_users.users (
                        organization_id, username, email, password_hash,
                        first_name, last_name, phone, avatar_url, is_active,
                        is_verified, preferences, created_by, updated_by
                    )
                    VALUES (
                        @OrganizationId, @Username, @Email, @PasswordHash,
                        @FirstName, @LastName, @Phone, @AvatarUrl, @IsActive,
                        @IsVerified, @Preferences::jsonb, @CreatedBy, @UpdatedBy
                    )
                    RETURNING id;";

            using var connection = await Dappercontext.GetOpenConnectionAsync();
            var newUserId = await connection.QuerySingleAsync<int>(sql, user);
            return newUserId;
        }

        public async Task UpdateUserVerificationStatusAsync(int id)
        {
            string sql = "UPDATE manage_users.users SET is_verified = true, updated_at = NOW() WHERE id = @Id";
            await _db.ExecuteAsync(sql, new { Id = id });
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
                @"SELECT u.id as UserId, u.username as UserName, u.email as Email, u.first_name as FirstName, r.role_name as RoleName,r.id as RoleId, u.is_active as IsActive
          FROM manage_users.users u join manage_users.user_roles ur on u.id=ur.user_id
		  join manage_users.roles r on ur.role_id=r.id
          WHERE u.username = @Username
            AND u.password_hash = @PasswordHash
            AND r.role_name = @Role
            AND u.is_active = TRUE",
                new { Username = username, PasswordHash = password, Role = role });
        }
        public async Task UpdateFailedLoginAsync(Guid extId, int attempts, DateTime? lockUntil)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE manage_users.users 
              SET failed_login_attempts = @Attempts, locked_until = @LockUntil, updated_at = @Now 
              WHERE ext_id = @ExtId",
                new
                {
                    Attempts = attempts,
                    LockUntil = lockUntil,
                    Now = DateTime.UtcNow,
                    ExtId = extId
                });
        }

        public async Task ResetFailedLoginAsync(int userId,Guid extId)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                @"UPDATE manage_users.users 
              SET failed_login_attempts = 0, locked_until = NULL, 
                  last_login_at = @Now, updated_at = @Now, updated_by = @UserId 
              WHERE ext_id = @ExtId and id=@UserId",
                new
                {
                    Now = DateTime.UtcNow,
                    UserId = userId,
                    ExtId=extId
                });
        }
        public async Task<int> CreateUserSessionAsync(int userId, string sessionToken, string? refreshToken)
        {
            try
            {
                using var connection = CreateConnection();
                var extId = Guid.NewGuid();
                var now = DateTime.UtcNow;
                var expiresAt = now.AddHours(1); // adjust as needed

                var insertQuery = @"
        INSERT INTO manage_users.user_sessions (
            ext_id, user_id, session_token, refresh_token, ip_address,
            user_agent, is_active, expires_at, created_at, last_accessed_at
        ) VALUES (
            @ExtId, @UserId, @SessionToken, @RefreshToken, null,
            @UserAgent, true, @ExpiresAt, @CreatedAt, @LastAccessedAt
        )
        RETURNING id;";

                var insertedId = await connection.ExecuteScalarAsync<int>(insertQuery, new
                {
                    ExtId = extId,
                    UserId = userId,
                    SessionToken = sessionToken,
                    RefreshToken = refreshToken,
                    UserAgent = "unknown",
                    ExpiresAt = expiresAt,
                    CreatedAt = now,
                    LastAccessedAt = now
                });

                return insertedId;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while creating session: " + ex.Message);
                throw; // This will help bubble the error to your API logger
            }
        }

        public async Task<bool> RbacAuditlog(int OrgainzationId, int UserId, string Action, int sessionId)
        {

            using var connection = CreateConnection();
            var query = @"
        INSERT INTO manage_users.rbac_audit_log (
            organization_id, 
            user_id, 
            action, 
            resource_type, 
            resource_id,
            ext_id,
            session_id, 
            created_at
        )
        VALUES (
            @OrganizationId, 
            @UserId, 
            @Action, 
            @ResourceType, 
            @ResorceId
            @Ext_id, 
            @SessionId, 
            @CreatedAt
        );";

            var parameters = new
            {
                OrganizationId = OrgainzationId,
                UserId,
                Action,
                ResourceType = "EndPoint",
                ResorceId=1,
                Ext_id = Guid.NewGuid(),
                SessionId = sessionId,
                CreatedAt = DateTime.UtcNow
            };

            var rowsAffected = await connection.ExecuteAsync(query, parameters);
            return rowsAffected > 0;
        }

        public async Task<UserSession?> GetUserSessionAsync(int userId, string accessToken, string refreshToken)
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
        public async Task<User> GetActiveUserByUsernameAsync(Guid extId)
        {
            string sql = "SELECT ext_id as ExtId, username,password_hash as PasswordHash,id FROM manage_users.users WHERE ext_id = @ExtId";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { ExtId = extId });
        }
    }
}
