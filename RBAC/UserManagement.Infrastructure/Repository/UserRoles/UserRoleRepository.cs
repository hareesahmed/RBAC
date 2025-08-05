using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace UserManagement.Infrastructure.Repository.UserRoles
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly IDbConnection _dbConnection;

        public UserRoleRepository(IConfiguration configuration)
        {
            _dbConnection = new NpgsqlConnection(configuration.GetConnectionString("PostgresConnection"));
        }
        public async Task<UserRole> GetUserRoleById(Guid ExtId)
        {
            var sql = @"SELECT 
                    ext_id As ext_id, 
                    user_id As UserId, 
                    role_id As RoleId, 
                    assigned_at As AssignedAt, 
                    assigned_by As AssignedBy, 
                    expires_at As ExpiresAt, 
                    assignment_context As AssignmentContext, 
                    is_deleted AS IsDeleted
                FROM manage_users.user_roles WHERE ext_id = @ExtId";

            return await _dbConnection.QueryFirstOrDefaultAsync<UserRole>(sql, new {ExtId = ExtId });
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

            var insertedId = await _dbConnection.ExecuteScalarAsync<Guid>(insertUserRoles, parameters);
            return insertedId;
        }

        public async Task<bool> DeleteUserRole(Guid ExtId)
        {
            var sql = @"
        UPDATE manage_users.user_roles
        SET is_deleted = true
        WHERE ext_id = @ExtId AND is_deleted = false";

            var affectedRows = await _dbConnection.ExecuteAsync(sql, new { ExtId });
            return affectedRows > 0;
        }

    }
}
