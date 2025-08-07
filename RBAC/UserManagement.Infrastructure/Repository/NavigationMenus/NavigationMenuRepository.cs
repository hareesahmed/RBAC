using Dapper;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.NavigationMenus
{
    public class NavigationMenuRepository : INavigationMenuRepository
    {
        private readonly IDbConnection _db;

        public NavigationMenuRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<NavigationMenu>> GetAllNavigationMenuAsync()
        {
            var sql = @"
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

            return await _db.QueryAsync<NavigationMenu>(sql);
        }

        public async Task<NavigationMenu> GetNavigationMenuByExtIdAsync(Guid extId)
        {
            var sql = @"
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

            return await _db.QueryFirstOrDefaultAsync<NavigationMenu>(sql, new { extId });
        }

        public async Task<Guid> CreateNavigationMenuAsync(NavigationMenu menu)
        {
            var sql = @"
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

            DateTime utcNow = DateTime.UtcNow;
            menu.CreatedAt = utcNow;
            menu.UpdatedAt = utcNow;

            await _db.ExecuteAsync(sql, menu);
            return menu.ExtId;
        }

        public async Task<bool> UpdateNavigationMenuByExtIdAsync(NavigationMenu menu)
        {
            var sql = @"
                UPDATE manage_users.navigation_menus SET 
                    name = @Name,
                    code = @Code,
                    description = @Description,
                    menu_type = @MenuType,
                    updated_by = @UpdatedBy,
                    updated_at = @UpdatedAt
                WHERE ext_id = @ExtId AND is_active = true AND is_deleted = false;
            ";

            menu.UpdatedAt = DateTime.UtcNow;

            var rows = await _db.ExecuteAsync(sql, menu);
            return rows > 0;
        }

        public async Task<bool> DeleteNavigationMenuByExtIdAsync(Guid extId)
        {
            var sql = @"
                UPDATE manage_users.navigation_menus SET 
                    is_active = false, 
                    is_deleted = true,
                    updated_by = 0,
                    updated_at = @UpdatedAt
                WHERE ext_id = @extId;
            ";

            var result = await _db.ExecuteAsync(sql, new
            {
                extId,
                UpdatedAt = DateTime.UtcNow
            });

            return result > 0;
        }
    }
}
