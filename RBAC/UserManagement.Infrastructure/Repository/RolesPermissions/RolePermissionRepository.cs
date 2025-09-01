using Dapper;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.RolesPermissions
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly DapperContext _dapperContext;

        public RolePermissionRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<Guid> CreateRolePermissionAsync(RolePermission rolePermission)
        {
          var insertRolePermissionQuery =RolePermissionQueries.Post;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            return await connection.ExecuteScalarAsync<Guid>(insertRolePermissionQuery, rolePermission);
        }

        public async Task<RolePermission?> GetRolePermissionByExtIdAsync(Guid extId)
        {
          var getByExtIdRolePermissionQuery =RolePermissionQueries.GetByExtId;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            return await connection.QueryFirstOrDefaultAsync<RolePermission>(getByExtIdRolePermissionQuery, new { ExtId = extId });
        }
    }
}
