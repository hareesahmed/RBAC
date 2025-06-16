using Npgsql;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Dapper;
using UserManagement.Domain.IRepository.Roles;

namespace UserManagement.Infrastructure.Repository.Roles
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDbConnection _dbConnection;

        public RoleRepository(IConfiguration configuration)
        {
            _dbConnection = new NpgsqlConnection(configuration.GetConnectionString("PostgresConnection"));
        }

        public async Task<IEnumerable<Role>> GetRole()
        {
            var sql = @"SELECT 
                    id, 
                    organization_id As OrganizationId, 
                    name, 
                    code, 
                    description, 
                    role_type, 
                    is_active, 
                    is_system_role, 
                    parent_role_id, 
                    created_at AS CreatedAt, 
                    updated_at AS UpdatedAt, 
                    created_by AS CreatedBy, 
                    updated_by AS UpdatedBy
                FROM manage_users.roles
                WHERE is_active = true AND is_deleted = false";

            return await _dbConnection.QueryAsync<Role>(sql);
        }

        public async Task<Role> GetRoleById(Guid id)
        {
            var sql = @"SELECT 
                    id AS Id, 
                    organization_id As OrganizationId, 
                    name, 
                    code, 
                    description, 
                    role_type, 
                    is_active, 
                    is_system_role, 
                    parent_role_id, 
                    created_at AS CreatedAt, 
                    updated_at AS UpdatedAt, 
                    created_by AS CreatedBy, 
                    updated_by AS UpdatedBy
                FROM manage_users.roles WHERE id= @Id";

            return await _dbConnection.QueryFirstOrDefaultAsync<Role>(sql, new { Id = id });
        }

        public async Task InsertRoleAsync(Role role)
        {
            var sql = @"
                     INSERT INTO manage_users.roles (
                         id, organization_id, name, code, description, role_type,
                         is_active, is_system_role, parent_role_id,
                         created_at, updated_at, created_by, updated_by,is_deleted,deleted_at
                     )
                     VALUES (
                         @Id, @OrganizationId, @Name, @Code, @Description, @RoleType,
                         @IsActive, @IsSystemRole, @ParentRoleId,
                         @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy,@IsDeleted,@Deleted_At
                     )";

            await _dbConnection.ExecuteAsync(sql, role);
        }

        public async Task UpdateRoleAsync(Role role)
        {
            var sql = @"
                     UPDATE manage_users.roles SET
                         organization_id = @OrganizationId,
                         name = @Name,
                         code = @Code,
                         description = @Description,
                         role_type = @RoleType,
                         is_active = @IsActive,
                         is_system_role = @IsSystemRole,
                         parent_role_id = @ParentRoleId,
                         updated_at = @UpdatedAt,
                         updated_by = @UpdatedBy
                     WHERE id = @Id";

            await _dbConnection.ExecuteAsync(sql, role);
        }

        public async Task<bool> DeleteRole(Guid Id)
        {
            var sql = @"update manage_users.roles set is_deleted=true,deleted_at= NOW() WHERE id = @Id";
            var affectedRows = await _dbConnection.ExecuteAsync(sql, new { Id });
            return affectedRows > 0;
        }
    }
}
