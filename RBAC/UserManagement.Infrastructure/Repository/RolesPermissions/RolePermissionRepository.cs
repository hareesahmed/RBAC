using Dapper;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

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
            const string insertRolePermissionQuery = @"
            INSERT INTO manage_users.role_permissions (
                role_id, permission_id, granted_at, granted_by
            )
            VALUES (
                @RoleId, @PermissionId, @GrantedAt, @GrantedBy
            )
            RETURNING ext_id;";

            using var connection = await _dapperContext.GetOpenConnectionAsync();
            return await connection.ExecuteScalarAsync<Guid>(insertRolePermissionQuery, rolePermission);
        }

        public async Task<RolePermission?> GetRolePermissionByExtIdAsync(Guid extId)
        {
            const string getByExtIdRolePermissionQuery = @"
            SELECT 
            id AS Id,
            role_id as RoleId, 
            permission_id as PermissionId, 
            granted_at as GrantedAt, 
            granted_by as GrantedBy,
            is_active AS IsActive,
            screen_id AS ScreenId,
            is_deleted AS IsDeleted,
            created_by AS CreatedBy,
            created_at AS CreatedAt,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
            FROM manage_users.role_permissions
            WHERE ext_id = @ExtId";

            using var connection = await _dapperContext.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<RolePermission>(getByExtIdRolePermissionQuery, new { ExtId = extId });
        }
    }
}
