using Dapper;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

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
            const string getAllPermissionQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    resource_id AS ResourceId,
                    permission_name AS Name,
                    permission_code AS Code,
                    action AS Action,
                    description AS Description,
                    is_system_permission AS IsSystemPermission,
                    is_active AS IsActive,
                    screen_id AS ScreenId,
                    is_deleted AS IsDeleted,
                    created_by AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM manage_users.permissions 
                WHERE is_deleted = false 
                ORDER BY created_at DESC";

            return await connection.QueryAsync<Permission>(getAllPermissionQuery);
        }

        public async Task<Permission?> GetPermissionByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
               const string getPermissionByIdQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    resource_id AS ResourceId,
                    permission_name AS Name,
                    permission_code AS Code,
                    action AS Action,
                    description AS Description,
                    is_system_permission AS IsSystemPermission,
                    is_active AS IsActive,
                    screen_id AS ScreenId,
                    is_deleted AS IsDeleted,
                    created_by AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM manage_users.permissions 
                WHERE ext_id = @ExtId AND is_deleted = false";

            return await connection.QueryFirstOrDefaultAsync<Permission>(getPermissionByIdQuery, new { ExtId = extId });
        }

        public async Task<Guid> CreatePermissionAsync(Permission permission)
        {
            using var connection = _dapperContext.CreateConnection();
            const string insertPermissionQuery = @"
            INSERT INTO manage_users.permissions
            (ext_id, resource_id, permission_name, permission_code, action, description, 
             is_system_permission, ""is_active"", created_at, updated_at)
            VALUES
            (@ExtId, @ResourceId, @Name, @Code, @Action, @Description, 
             @IsSystemPermission, @IsActive, @CreatedAt, @UpdatedAt)";

            permission.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(insertPermissionQuery, permission);
            return result > 0 ? permission.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdatePermissionAsync(Permission permission)
        {
            using var connection = _dapperContext.CreateConnection();
            const string updatePermissionQuery = @"
            UPDATE manage_users.permissions
            SET resource_id = @ResourceId,
                permission_name = @Name,
                permission_code = @Code,
                action = @Action,
                description = @Description,
                is_system_permission = @IsSystemPermission,
                is_active = @IsActive,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(updatePermissionQuery, permission);
            return result > 0;
        }

        public async Task<bool> DeletePermissionByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            const string deletePermissionQuery = @"
            UPDATE manage_users.permissions 
            SET is_deleted = true, is_active = false 
            WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(deletePermissionQuery, new { ExtId = extId });
            return result > 0;
        }
    }

}
