using Dapper;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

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
            var getAllRoleQuery = @"SELECT 
                    ext_id as ExtId, 
                    organization_id As OrganizationId, 
                    role_name as Name, 
                    role_code as Code, 
                    description, 
                    role_type as RoleType, 
                    is_active as IsActive, 
                    is_system_role as IsSystemRole, 
                    parent_role_id as ParentRoleId, 
                    created_at AS created_at, 
                    updated_at AS updated_at, 
                    created_by AS created_by, 
                    updated_by AS updated_by
                FROM manage_users.roles
                WHERE is_active = true AND is_deleted = false";
            return await connection.QueryAsync<Role>(getAllRoleQuery);
        }

        public async Task<Role?> GetRoleByExtId(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getByIdRoleQuery = @"SELECT 
                    id as Id,
                    ext_id As ext_id, 
                    organization_id As OrganizationId, 
                    role_name as Name, 
                    role_code as Code, 
                    description, 
                    role_type as RoleType, 
                    is_active as IsActive, 
                    is_system_role as IsSystemRole, 
                    parent_role_id as ParentRoleId,
                    created_at AS created_at, 
                    updated_at AS updated_at, 
                    created_by AS created_by, 
                    updated_by AS updated_by
                FROM manage_users.roles WHERE ext_id= @ExtId";

            return await connection.QueryFirstOrDefaultAsync<Role>(getByIdRoleQuery, new {ExtId = extId });
        }

        public async Task<Guid> CreateRoleAsync(Role role)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var insertRoleQuery = @"
                     INSERT INTO manage_users.roles (
                         ext_id, organization_id, role_name, role_code, description, role_type,
                         is_active, is_system_role, parent_role_id,
                         created_at, updated_at, created_by, updated_by,is_deleted
                     )
                     VALUES (
                         @ExtId, @OrganizationId, @Name, @Code, @Description, @RoleType,
                         @IsActive, @IsSystemRole, @ParentRoleId,
                         @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy,@IsDeleted
                     )  RETURNING ext_id;";
            var result = await connection.ExecuteScalarAsync<Guid>(insertRoleQuery, role);
            return result != Guid.Empty ? result : Guid.Empty;

        }

        public async Task<bool> UpdateRoleAsync(Role role)
        {
            using var connection = _dapperContext.CreateConnection();
            var updateRoleQuery = @"
                     UPDATE manage_users.roles SET
                         organization_id = @OrganizationId,
                         role_name = @Name,
                         role_code = @Code,
                         description = @Description,
                         role_type = @RoleType,
                         is_active = @IsActive,
                         is_system_role = @IsSystemRole,
                         parent_role_id = @ParentRoleId,
                         updated_at = @UpdatedAt,
                         updated_by = @UpdatedBy
                     WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(updateRoleQuery, role);
            return result > 0;
        }

        public async Task<bool> DeleteRoleByExtId(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteRoleQuery = @"update manage_users.roles set is_deleted=true , is_active = false WHERE ext_id =@ExtId";
            var response = await connection.ExecuteAsync(deleteRoleQuery, new { extId });
            return response > 0;
        }
        public async Task<ResponseEntity<List<string>>> GetRoleByUserName(string userName)
        {
            var sql = @"
            SELECT r.role_name        
            FROM manage_users.users AS u
            LEFT JOIN manage_users.user_roles AS ur ON ur.user_id = u.id
            LEFT JOIN manage_users.roles AS r ON ur.role_id = r.id
            WHERE u.username = @UserName";

            using (var connection = await _dapperContext.GetOpenConnectionAsync())
            {
                var roles = (await connection.QueryAsync<string>(
                    sql,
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
