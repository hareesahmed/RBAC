using Dapper;
using System.Text.Json;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.UserRoles
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly DapperContext _dapperContext;
        public UserRoleRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }
        public async Task<UserRole> GetUserRoleByExtId(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getAllUserRoleQuery = UserRoleQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<UserRole>(getAllUserRoleQuery, new {ExtId = extId });
        }

        public async Task<Guid> InsertUserRoleAsync(UserRole userRole)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var insertUserRoles = UserRoleQueries.Post;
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

            var createUserRoleQuery = await connection.ExecuteScalarAsync<Guid>(insertUserRoles, parameters);
            return createUserRoleQuery;
        }

        public async Task<bool> DeleteUserRoleByExtId(Guid extId)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var deleteUserRoleQuery = UserRoleQueries.Delete;

            var result = await connection.ExecuteAsync(deleteUserRoleQuery, new { extId });
            return result > 0;
        }

    }
}
