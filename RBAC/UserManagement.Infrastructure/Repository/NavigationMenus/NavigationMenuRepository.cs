using Dapper;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Repository.NavigationMenus
{
    public class NavigationMenuRepository : INavigationMenuRepository
    {
        private readonly DapperContext _dapperContext;
        public NavigationMenuRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<NavigationMenu>> GetAllNavigationMenuAsync()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllNavigationQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    organization_id AS OrganizationId,
                    name AS Name,
                    code AS Code,
                    description AS Description,
                    menu_type AS MenuType,
                    is_active AS IsActive,
                    created_by AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM manage_users.navigation_menus
                WHERE is_active = true AND is_deleted = false
                ORDER BY created_at DESC;
            ";

            return await connection.QueryAsync<NavigationMenu>(getAllNavigationQuery);
        }

        public async Task<NavigationMenu> GetNavigationMenuByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getNavigationByExtIdQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    organization_id AS OrganizationId,
                    name AS Name,
                    code AS Code,
                    description AS Description,
                    menu_type AS MenuType,
                    is_active AS IsActive,
                    created_by AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM manage_users.navigation_menus
                WHERE ext_id = @extId AND is_active = true AND is_deleted = false;
            ";

            return await connection.QueryFirstOrDefaultAsync<NavigationMenu>(getNavigationByExtIdQuery, new {ExtId= extId });
        }

        public async Task<Guid> CreateNavigationMenuAsync(NavigationMenu menu)
        {
            using var connection = _dapperContext.CreateConnection();
            var insertNavigationQuery = @"
                INSERT INTO manage_users.navigation_menus 
                (
                    ext_id, organization_id, name, code, description, menu_type, 
                    is_active, is_deleted, created_by, created_at, updated_by, updated_at
                )
                VALUES 
                (
                    @ExtId, @OrganizationId, @Name, @Code, @Description, @MenuType, 
                    true, false, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
                );
            ";
           var result= await connection.ExecuteAsync(insertNavigationQuery, menu);
            return result > 0 ? menu.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateNavigationMenuByExtIdAsync(NavigationMenu menu)
        {
            using var connection = _dapperContext.CreateConnection();
            var updateNavigationQuery = @"
                UPDATE manage_users.navigation_menus SET 
                    name = @Name,
                    code = @Code,
                    description = @Description,
                    menu_type = @MenuType,
                    updated_by = @UpdatedBy,
                    updated_at = @UpdatedAt
                WHERE ext_id = @ExtId AND is_active = true AND is_deleted = false;
            ";
            var result = await connection.ExecuteAsync(updateNavigationQuery, menu);
            return result > 0;
        }

        public async Task<bool> DeleteNavigationMenuByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteNavigationQuery = @"
                UPDATE manage_users.navigation_menus SET 
                    is_active = false, 
                    is_deleted = true,
                    updated_by = 0,
                    updated_at = @UpdatedAt
                WHERE ext_id = @ExtId;
            ";
            var result = await connection.ExecuteAsync(deleteNavigationQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
