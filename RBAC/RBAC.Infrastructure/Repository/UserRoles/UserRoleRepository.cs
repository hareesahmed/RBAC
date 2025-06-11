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
        public Task<UserRole> GetUserRoleById(Guid Id)
        {
            throw new NotImplementedException();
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
            var sql = @"DELETE FROM manage_users.user_roles WHERE id = @Id";
            var affectedRows = await _dbConnection.ExecuteAsync(sql, new { Id });
            return affectedRows > 0;
        }

    }
}
