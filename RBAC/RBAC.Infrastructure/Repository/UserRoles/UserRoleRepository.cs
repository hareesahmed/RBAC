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

namespace UserManagement.Infrastructure.Repository.UserRoles
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly IDbConnection _dbConnection;

        public UserRoleRepository(IConfiguration configuration)
        {
            _dbConnection = new NpgsqlConnection(configuration.GetConnectionString("PostgresConnection"));
        }
        public async Task<UserRole> GetUserRoleById(Guid Id)
        {
            var sql = @"SELECT 
                    id AS Id, 
                    user_id As UserId, 
                    role_id As RoleId, 
                    assigned_at As AssignedAt, 
                    assigned_by As AssignedBy, 
                    expires_at As ExpiresAt, 
                    is_active As IsActive, 
                    assignment_context As AssignmentContext, 
                    is_deleted AS IsDeleted, 
                    deleted_at AS DeletedAt 
                FROM manage_users.user_roles WHERE id= @Id";

            return await _dbConnection.QueryFirstOrDefaultAsync<UserRole>(sql, new { Id = Id });
        }

        public async Task InsertUserRoleAsync(UserRole userRole)
        {
            var insertUserRoles = @"
                     INSERT INTO manage_users.user_roles (
                         id, user_id, role_id, assigned_at, assigned_by, expires_at,
                         is_active, assignment_context
                     )
                     VALUES (
                         @Id, @UserId, @RoleId, @AssignedAt, @AssignedBy, @ExpiresAt,
                         @IsActive, @AssignmentContext :: jsonb
                     )";

          await _dbConnection.ExecuteAsync(insertUserRoles, userRole);
        }

        public async Task<bool> DeleteUserRole(Guid Id)
        {
            var sql = @"Update manage_users.user_roles set is_deleted=true,deleted_at= NOW() WHERE id = @Id";
            var affectedRows = await _dbConnection.ExecuteAsync(sql, new { Id });
            return affectedRows > 0;
        }

    }
}
