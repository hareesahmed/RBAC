using Dapper;
using Microsoft.EntityFrameworkCore.Metadata;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
        public async Task<IEnumerable<NavigationMenu>> GetAllAsync()
        {
            var sql = @"
                SELECT 
                    id, organization_id, name, code, description, 
                    menu_type, is_active, created_at, updated_at
                FROM manage_users.navigation_menus
                WHERE is_active = true and is_deleted=false
                ORDER BY created_at DESC;
            ";
            return await _db.QueryAsync<NavigationMenu>(sql);
        }

        public async Task<NavigationMenu> GetByIdAsync(Guid id)
        {
            var sql = @"
                SELECT 
                    id, organization_id, name, code, description, 
                    menu_type, is_active, created_at, updated_at
                FROM manage_users.navigation_menus
                WHERE id = @Id AND is_active = true;
            ";
            return await _db.QueryFirstOrDefaultAsync<NavigationMenu>(sql, new { Id = id });
        }

        public async Task<Guid> CreateAsync(NavigationMenu menu)
        {
            var sql = @"
                INSERT INTO manage_users.navigation_menus 
                (id, organization_id, name, code, description, menu_type, is_active, is_deleted, created_at, updated_at) VALUES (@Id, @OrganizationId, @Name, @Code, @Description, @MenuType, true, false, @CreatedAt, @UpdatedAt);
            ";
            menu.Id = Guid.NewGuid();
            menu.CreatedAt = menu.UpdatedAt = DateTimeOffset.UtcNow;

            await _db.ExecuteAsync(sql, menu);
            return menu.Id;
        }

        public async Task<bool> UpdateAsync(NavigationMenu menu)
        {
            var sql = @"
                UPDATE manage_users.navigation_menus SET 
                    name = @Name,
                    code = @Code,
                    description = @Description,
                    menu_type = @MenuType,
                    updated_at = @UpdatedAt
                WHERE id = @Id AND is_active = true;
            ";

            menu.UpdatedAt = DateTimeOffset.UtcNow;

            var rows = await _db.ExecuteAsync(sql, menu);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var sql = @"
        UPDATE manage_users.navigation_menus SET 
            is_active = false, 
            is_deleted = true,
            updated_at = @UpdatedAt,
            deleted_at = @DeletedAt
        WHERE id = @Id;
            ";

            var result = await _db.ExecuteAsync(sql, new
            {
                Id = id,
                UpdatedAt = DateTimeOffset.UtcNow,
                DeletedAt = DateTimeOffset.UtcNow
            });

            return result > 0;
        }
    }
}
