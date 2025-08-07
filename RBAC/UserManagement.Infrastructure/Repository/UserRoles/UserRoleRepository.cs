using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;
using System.Text.Json;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Infrastructure.Repository.UserRoles
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly IDbConnection _dbConnection;

        public UserRoleRepository(IConfiguration configuration)
        {
            _dbConnection = new NpgsqlConnection(configuration.GetConnectionString("PostgresConnection"));
        }
        public async Task<UserRole> GetUserRoleByExtId(Guid extId)
        {
            var getAllUserRoleQuery = @"SELECT 
                    ext_id As ext_id, 
                    user_id As UserId, 
                    role_id As RoleId, 
                    assigned_at As AssignedAt, 
                    assigned_by As AssignedBy, 
                    expires_at As ExpiresAt, 
                    assignment_context As AssignmentContext, 
                    is_deleted AS IsDeleted
                FROM manage_users.user_roles WHERE ext_id = @ExtId";

            return await _dbConnection.QueryFirstOrDefaultAsync<UserRole>(getAllUserRoleQuery, new {ExtId = extId });
        }

        public async Task<Guid> InsertUserRoleAsync(UserRole userRole)
        {
            var insertUserRoles = @"
                     INSERT INTO manage_users.user_roles (
                         ext_id, user_id, role_id, assigned_at, assigned_by, expires_at,
                        assignment_context
                     )
                     VALUES (
                         @ExtId, @UserId, @RoleId, @AssignedAt, @AssignedBy, @ExpiresAt,
                          @AssignmentContext :: jsonb
                     )RETURNING ext_id;";
            var parameters = new
            {
                userRole.ExtId,
                userRole.UserId,
                userRole.RoleId,
                userRole.AssignedAt,
                userRole.AssignedBy,
                userRole.ExpiresAt,
                AssignmentContext = JsonSerializer.Serialize(userRole.AssignmentContext)
            };

            var createUserRoleQuery = await _dbConnection.ExecuteScalarAsync<Guid>(insertUserRoles, parameters);
            return createUserRoleQuery;
        }

        public async Task<bool> DeleteUserRoleByExtId(Guid extId)
        {
            var deleteUserRoleQuery = @"
                UPDATE manage_users.user_roles
                SET is_deleted = true
                WHERE ext_id = @extId";

            var result = await _dbConnection.ExecuteAsync(deleteUserRoleQuery, new { extId });
            return result > 0;
        }

    }
}
