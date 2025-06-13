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
                    id,
                    menu_id,
                    screen_id,
                    parent_item_id,
                    title,
                    icon,
                    sort_order,
                    is_active,
                    is_separator,
                    external_url,
                    badge_text,
                    metadata,
                    created_at,
                    updated_at
                FROM manage_users.menu_items
                WHERE is_active = true and is_deleted = false
                ORDER BY sort_order;
            ";
            return await _db.QueryAsync<MenuItem>(sql);
        }

        public async Task<MenuItem> GetByIdAsync(Guid id)
        {
            var sql = @"
                SELECT 
                    id,
                    menu_id,
                    screen_id,
                    parent_item_id,
                    title,
                    icon,
                    sort_order,
                    is_active,
                    is_separator,
                    external_url,
                    badge_text,
                    metadata,
                    created_at,
                    updated_at
                FROM manage_users.menu_items
                WHERE id = @Id AND is_active = true and is_deleted = false;
            ";

            return await _db.QueryFirstOrDefaultAsync<MenuItem>(sql, new { Id = id });
        }
        public async Task<Guid> CreateAsync(MenuItem item)
        {
            var sql = @"
            INSERT INTO manage_users.menu_items 
            (id, menu_id, screen_id, parent_item_id, title, icon, sort_order, is_active, is_separator, external_url, badge_text, metadata, created_at, updated_at,is_deleted,deleted_at)
            VALUES (@Id, @menu_id, @ScreenId, @ParentItemId, @Title, @Icon, @SortOrder, true, @IsSeparator, @ExternalUrl, @BadgeText, @Metadata::jsonb, @created_at, @updated_at,@IsDeleted,@DeletedAt);
        ";

            item.Id = Guid.NewGuid();
            item.created_at = item.updated_at = DateTimeOffset.UtcNow;
            item.IsDeleted = false;
            item.DeletedAt = null;

            await _db.ExecuteAsync(sql, item);
            return item.Id;
        }
        public async Task<bool> UpdateAsync(MenuItem item)
        {
            var sql = @"
            UPDATE manage_users.menu_items SET 
                menu_id = @Menu_Id,
                screen_id = @ScreenId,
                parent_item_id = @ParentItemId,
                title = @Title,
                icon = @Icon,
                sort_order = @SortOrder,
                is_separator = @IsSeparator,
                external_url = @ExternalUrl,
                badge_text = @BadgeText,
                metadata = @Metadata::jsonb,
                updated_at = @Updated_At
            WHERE id = @Id AND is_active = true;
        ";

            item.updated_at = DateTimeOffset.UtcNow;
            var rows = await _db.ExecuteAsync(sql, item);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var sql = @"
                UPDATE manage_users.menu_items 
                SET 
                    is_active = false,
                    is_deleted = true,
                    deleted_at = @DeletedAt,
                    updated_at = @UpdatedAt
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
