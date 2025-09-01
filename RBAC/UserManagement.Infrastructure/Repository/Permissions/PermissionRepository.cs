using Dapper;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Permissions
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly DapperContext _dapperContext;
        public PermissionRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Permission>> GetAllPermissionsAsync()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllPermissionQuery = PermissionQueries.GetAll;
            return await connection.QueryAsync<Permission>(getAllPermissionQuery);
        }

        public async Task<Permission?> GetPermissionByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getPermissionByIdQuery = PermissionQueries.GetByExtId;
            return await connection.QueryFirstOrDefaultAsync<Permission>(getPermissionByIdQuery, new { ExtId = extId });
        }

        public async Task<Guid> CreatePermissionAsync(Permission permission)
        {
            using var connection = _dapperContext.CreateConnection();

            var insertPermissionQuery = PermissionQueries.Post;

            var result = await connection.ExecuteAsync(insertPermissionQuery, permission);
            return result > 0 ? permission.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdatePermissionByExtIdAsync(Permission permission)
        {
            using var connection = _dapperContext.CreateConnection();

           var updatePermissionQuery = PermissionQueries.Put;

            var result = await connection.ExecuteAsync(updatePermissionQuery, permission);
            return result > 0;
        }

        public async Task<bool> DeletePermissionByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var deletePermissionQuery = PermissionQueries.Delete;

            var result = await connection.ExecuteAsync(deletePermissionQuery, new { ExtId = extId });
            return result > 0;
        }
    }

}
