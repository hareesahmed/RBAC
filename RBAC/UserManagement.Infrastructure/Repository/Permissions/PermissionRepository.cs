using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.Permissions
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly DapperContext _connectionFactory;

        public PermissionRepository(DapperContext connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<IEnumerable<Permission>> GetAllPermissionsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @" SELECT 
                                    id AS Id,
                                    resource_id AS ResourceId,
                                    name AS Name,
                                    code AS Code,
                                    action AS Action,
                                    description AS Description,
                                    is_system_permission AS IsSystemPermission,
                                    created_at AS CreatedAt,
                                    updated_at AS UpdatedAt
                                FROM manage_users.permissions where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<Permission>(sql);
        }
        public async Task<Permission?> GetPermissionByIdAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"SELECT 
                                    id AS Id,
                                    resource_id AS ResourceId,
                                    name AS Name,
                                    code AS Code,
                                    action AS Action,
                                    description AS Description,
                                    is_system_permission AS IsSystemPermission,
                                    created_at AS CreatedAt,
                                    updated_at AS UpdatedAt
                                FROM manage_users.permissions WHERE id = @Id and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<Permission>(sql, new { Id = id });
        }
        public async Task<Guid> CreatePermissionAsync(Permission permission)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
            INSERT INTO manage_users.permissions
            (id, resource_id, name, code, action, description, is_system_permission, created_at, updated_at)
            VALUES
            (@Id, @ResourceId, @Name, @Code, @Action, @Description, @IsSystemPermission, @CreatedAt, @UpdatedAt)";

            permission.Id = Guid.NewGuid();
            var result = await connection.ExecuteAsync(sql, permission);
            return result > 0 ? permission.Id : Guid.Empty;
        }
        public async Task<bool> UpdatePermissionAsync(Permission permission)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
            UPDATE manage_users.permissions
            SET resource_id = @ResourceId,
                name = @Name,
                code = @Code,
                action = @Action,
                description = @Description,
                is_system_permission = @IsSystemPermission,
                updated_at = @UpdatedAt
            WHERE id = @Id";

            var result = await connection.ExecuteAsync(sql, permission);
            return result > 0;
        }
        public async Task<bool> DeletePermissionAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"Update manage_users.permissions set is_deleted=true,deleted_at=Now() WHERE id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            return result > 0;
        }

    }

}
