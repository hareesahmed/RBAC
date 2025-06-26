using BCrypt.Net;
using Dapper;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Requests;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.Auth
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IDbConnection _db;
        private readonly DapperContext Dappercontext;

        public AuthRepository(IDbConnection db, DapperContext dappercontext)
        {
            _db = db;
            Dappercontext = dappercontext;
        }
        private IDbConnection CreateConnection()
        {
            return Dappercontext.CreateConnection();
        }

        public async Task<(Guid ExtId, string PasswordHash)?> GetUserByIdAsync(Guid userId)
        {
            string sql = "SELECT ext_id, password_hash FROM manage_users.users WHERE ext_id = @ExtId";
            var user = await _db.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = userId });

            if (user == null)
                return null;

            return (user.Id, (string)user.PasswordHash);
        }

        public async Task UpdatePasswordAsync(Guid userId, string newPasswordHash)
        {
            string sql = "UPDATE manage_users.users SET PasswordHash = @PasswordHash, UpdatedAt = NOW(),password_changed_at=NOW() WHERE ext_id = @ExtId";
            await _db.ExecuteAsync(sql, new { PasswordHash = newPasswordHash, Id = userId });
        }
        public async Task<User> GetActiveUserByUsernameAsync(string username)
        {
            string sql = "SELECT username,password_hash,id FROM manage_users.users WHERE username = @Username";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<IEnumerable<string>> GetRolesByUserIdAsync(Guid userId)
        {
            string sql = @"
            SELECT r.code
            FROM manage_users.roles r
            JOIN manage_users.user_roles ur ON r.Id = ur.role_id
            WHERE ur.user_id = @UserId AND ur.is_active = true";

            return await _db.QueryAsync<string>(sql, new { UserId = userId });
        }
        public async Task<Guid> RegisterUserAsync(User user)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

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
                user.OrganizationId,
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
            string sql = "UPDATE manage_users.users SET IsVerified = true, UpdatedAt = NOW() WHERE ext_id = @ExtId";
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
              SET failed_login_attempts = @Attempts, locked_until = @LockUntil, UpdatedAt = @Now 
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
                  last_login_at = @Now, UpdatedAt = @Now, UpdatedBy = @UserId 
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
            ext_id, user_id, session_token, refresh_token, ip_address,
            user_agent, is_active, expires_at, created_at, last_accessed_at
        ) VALUES (
            @ExtId, @UserId, @SessionToken, @RefreshToken, null,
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

        public async Task<bool> InvalidateSessionAsync(string sessionToken)
        {
            using var connection = CreateConnection();
            var query = @"
        UPDATE manage_users.user_sessions
        SET is_active = false,
            last_accessed_at = @Now
        WHERE session_token = @SessionToken";

            var rows = await connection.ExecuteAsync(query, new
            {
                SessionToken = sessionToken,
                Now = DateTime.UtcNow
            });

            return rows > 0;
        }

        public async Task<bool> RbacAuditlog(int OrgainzationId, Guid UserId, string Action, Guid sessionId)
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
                UserId = UserId,
                Action = Action,
                ResourceType = "SomeResource",
                ResourceId = Guid.NewGuid(),
                SessionId = sessionId,
                CreatedAt = DateTime.UtcNow
            };

            var rowsAffected = await connection.ExecuteAsync(query, parameters);
            return rowsAffected > 0;
        }
    }
}




