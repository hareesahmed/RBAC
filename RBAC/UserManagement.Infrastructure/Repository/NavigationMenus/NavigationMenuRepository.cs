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
                   id, ext_id, organization_id as OrganizationId, name, code, description, 
                    menu_type, is_active, created_at as CreatedAt, updated_at as UpdatedAt
                FROM manage_users.navigation_menus
                WHERE is_active = true and is_deleted=false
                ORDER BY created_at DESC;
            ";
            return await _db.QueryAsync<NavigationMenu>(sql);
        }

        public async Task<NavigationMenu> GetByIdAsync(Guid ExtId)
        {
            var sql = @"
                SELECT 
                    ext_id, organization_id as OrganizationId, name, code, description, 
                    menu_type, is_active, created_at as CreatedAt, updated_at as UpdatedAt
                FROM manage_users.navigation_menus
                WHERE ext_id = @ExtId AND is_active = true;
            ";
            return await _db.QueryFirstOrDefaultAsync<NavigationMenu>(sql, new {ExtId = ExtId });
        }

        public async Task<Guid> CreateAsync(NavigationMenu menu)
        {
            var sql = @"
                INSERT INTO manage_users.navigation_menus 
                (ext_id, organization_id, name, code, description, menu_type, is_active, is_deleted, created_at, updated_at) VALUES (@ExtId, @OrganizationId, @Name, @Code, @Description, @MenuType, true, false, @CreatedAt, @UpdatedAt);
            ";
            menu.ExtId = Guid.NewGuid();
            DateTime utcNow = DateTime.UtcNow;
            menu.CreatedAt = utcNow;
            menu.UpdatedAt = utcNow;
            await _db.ExecuteAsync(sql, menu);
            return menu.ExtId;
        }

        public async Task<bool> UpdateAsync(NavigationMenu menu)
        {
            var sql = @"
                UPDATE manage_users.navigation_menus SET 
                    name = @Name,
                    code = @Code,
                    description = @Description,
                    menu_type = @MenuType,
                    UpdatedAt = @UpdatedAt
                WHERE ext_id = @ExtId AND is_active = true;
            ";

            menu.UpdatedAt = DateTime.UtcNow;

            var rows = await _db.ExecuteAsync(sql, menu);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid ExtId)
        {
            var sql = @"
        UPDATE manage_users.navigation_menus SET 
            is_active = false, 
            is_deleted = true
        WHERE ext_id = @ExtId;
            ";

            var result = await _db.ExecuteAsync(sql, new
            {
               ExtId = ExtId,
                UpdatedAt = DateTimeOffset.UtcNow,
                DeletedAt = DateTimeOffset.UtcNow
            });

            return result > 0;
        }
    }
}
