using Dapper;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DapperContext _dapperContext;
        public RoleRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }
        public async Task<IEnumerable<Role>> GetAllRole()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllRoleQuery = RoleQueries.GetAll;
            return await connection.QueryAsync<Role>(getAllRoleQuery);
        }

        public async Task<Role?> GetRoleByExtId(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getByIdRoleQuery = RoleQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<Role>(getByIdRoleQuery, new {ExtId = extId });
        }

        public async Task<Guid> CreateRoleAsync(Role role)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var insertRoleQuery = RoleQueries.Post;

            var result = await connection.ExecuteScalarAsync<Guid>(insertRoleQuery, role);
            return result != Guid.Empty ? result : Guid.Empty;

        }

        public async Task<bool> UpdateRoleAsync(Role role)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateRoleQuery = RoleQueries.Put;

            var result = await connection.ExecuteAsync(updateRoleQuery, role);
            return result > 0;
        }

        public async Task<bool> DeleteRoleByExtId(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var deleteRoleQuery = RoleQueries.Delete;

            var response = await connection.ExecuteAsync(deleteRoleQuery, new { extId });
            return response > 0;
        }
        public async Task<ResponseEntity<List<string>>> GetRoleByUserName(string userName)
        {
            var getRoleByUsername = RoleQueries.GetUsername;


            using (var connection = await _dapperContext.GetOpenConnectionAsync())
            {
                var roles = (await connection.QueryAsync<string>(
                    getRoleByUsername,
                    new { UserName = userName }
                )).ToList();

                return new ResponseEntity<List<string>>
                {
                    Result = roles,
                    Success = true,
                    Message = roles.Any() ? "Roles found successfully" : "No roles found."
                };
            }
        }

    }
}
