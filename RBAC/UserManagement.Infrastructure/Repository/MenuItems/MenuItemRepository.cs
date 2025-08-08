using Dapper;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Repository.MenuItems
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly DapperContext _dapperContext;
        public MenuItemRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }
        public async Task<IEnumerable<MenuItem>> GetAllMenuItemAsync()
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var getAllMenuItemQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    menu_id AS MenuId,
                    screen_id As ScreenId,                 
                    parent_item_id AS ParentItemId,
                    title AS Title,
                    icon AS Icon,
                    sort_order AS SortOrder,
                    is_separator AS IsSeparator,
                    external_url AS ExternalUrl,
                    badge_text AS BadgeText,
                    metadata AS Metadata,
                    is_active AS IsActive,
                    is_deleted As IsDeleted,                
                    created_by AS CreatedBy,
                    created_at AS CreatedAt,
                    updated_by AS UpdatedBy,
                    updated_at AS UpdatedAt
                FROM manage_users.menu_items
                WHERE is_active = true AND is_deleted = false;
            ";
            return await connection.QueryAsync<MenuItem>(getAllMenuItemQuery);
        }
        public async Task<MenuItem?> GetMenuItemByExtId(Guid extId)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var getMenuItemByExtIdQuery = @"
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
                  WHERE ext_id = @extId AND is_active = true AND is_deleted = false;";
            return await connection.QueryFirstOrDefaultAsync<MenuItem>(getMenuItemByExtIdQuery, new { extId });
        }

        public async Task<Guid> CreateMenuItemAsync(MenuItem menuItem)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var insertMenuItemQuery = @"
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
                )";
            return await connection.ExecuteScalarAsync<Guid>(insertMenuItemQuery, menuItem);
        }

        public async Task<bool> UpdateMenuItemByExtIdAsync(MenuItem menuItem)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var updateMenuItemQuery = @"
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
            var response = await connection.ExecuteAsync(updateMenuItemQuery, menuItem);
            return response > 0;
        }

        public async Task<bool> DeleteMenuItemByExtIdAsync(Guid extId)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var deleteMenuItemQuery = @"
                 UPDATE manage_users.menu_items
                 SET is_active = false, is_deleted = true,
                     updated_at = Now()
                 WHERE ext_id = @ExtId;";
            var response = await connection.ExecuteAsync(deleteMenuItemQuery, new{ExtId= extId });
            return response > 0;
        }
    }
}
