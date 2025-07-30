using Dapper;
using Microsoft.Extensions.Configuration;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.MenuItems
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly IDbConnection _db;

        public MenuItemRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<MenuItem>> GetAllAsync()
        {
            var sql = @"
        SELECT 
            id AS Id,
            ext_id AS ExtId,
            menu_id AS MenuId,
            screen_id,                 
            parent_item_id AS ParentItemId,
            title AS Title,
            icon AS Icon,
            sort_order AS SortOrder,
            is_separator AS IsSeparator,
            external_url AS ExternalUrl,
            badge_text AS BadgeText,
            metadata AS Metadata,
            is_active AS IsActive,
            is_deleted,                
            created_by AS CreatedBy,
            created_at AS CreatedAt,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
        FROM manage_users.menu_items
        WHERE is_active = true AND is_deleted = false;
    ";

            return await _db.QueryAsync<MenuItem>(sql);
        }
        public async Task<MenuItem> GetByext_idAsync(Guid extId)
        {
            var sql = @"
        SELECT 
            id AS Id,
            ext_id AS ExtId,
            menu_id AS MenuId,
            screen_id,                  
            parent_item_id AS ParentItemId,
            title AS Title,
            icon AS Icon,
            sort_order AS SortOrder,
            is_separator AS IsSeparator,
            external_url AS ExternalUrl,
            badge_text AS BadgeText,
            metadata AS Metadata,
            is_active AS IsActive,
            is_deleted,                 
            created_by AS CreatedBy,
            created_at AS CreatedAt,
            updated_by AS UpdatedBy,
            updated_at AS UpdatedAt
        FROM manage_users.menu_items
        WHERE ext_id = @extId AND is_active = true AND is_deleted = false;
    ";

            return await _db.QueryFirstOrDefaultAsync<MenuItem>(sql, new { extId });
        }

        public async Task<Guid> CreateAsync(MenuItem menuItem)
        {
            var sql = @"
            INSERT INTO manage_users.menu_items (
                ext_id, menu_id, screen_id, parent_item_id,
                title, icon, sort_order, is_separator,
                external_url, badge_text, metadata,
                is_active, is_deleted,
                created_by, created_at,
                updated_by, updated_at
            )
            VALUES (
                @ExtId, @MenuId, @ScreenId, @ParentItemId,
                @Title, @Icon, @SortOrder, @IsSeparator,
                @ExternalUrl, @BadgeText, @Metadata::jsonb,
                @IsActive, @IsDeleted,
                @CreatedBy, @CreatedAt,
                @UpdatedBy, @UpdatedAt
            )
            RETURNING ext_id;
        ";

            menuItem.ExtId = Guid.NewGuid();
            menuItem.CreatedAt = DateTime.UtcNow;
            menuItem.UpdatedAt = DateTime.UtcNow;

            return await _db.ExecuteScalarAsync<Guid>(sql, menuItem);
        }

        public async Task<bool> UpdateAsync(MenuItem menuItem)
        {
            var sql = @"
            UPDATE manage_users.menu_items SET
                screen_id = @ScreenId,
                parent_item_id = @ParentItemId,
                title = @Title,
                icon = @Icon,
                sort_order = @SortOrder,
                is_separator = @IsSeparator,
                external_url = @ExternalUrl,
                badge_text = @BadgeText,
                metadata = @Metadata::jsonb,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
        ";

            menuItem.UpdatedAt = DateTime.UtcNow;

            var rows = await _db.ExecuteAsync(sql, menuItem);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid extId)
        {
            var sql = @"
            UPDATE manage_users.menu_items
            SET is_active = false, is_deleted = true,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;
        ";

            var rows = await _db.ExecuteAsync(sql, new
            {
                extId,
                UpdatedAt = DateTime.UtcNow
            });

            return rows > 0;
        }
    }
}
