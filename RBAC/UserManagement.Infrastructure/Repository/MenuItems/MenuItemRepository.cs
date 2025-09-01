using Dapper;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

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

            var getAllMenuItemQuery = MenuItemQueries.GetAll;

            return await connection.QueryAsync<MenuItem>(getAllMenuItemQuery);
        }
        public async Task<MenuItem?> GetMenuItemByExtId(Guid extId)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var getMenuItemByExtIdQuery = MenuItemQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<MenuItem>(getMenuItemByExtIdQuery, new { extId });
        }

        public async Task<Guid> CreateMenuItemAsync(MenuItem menuItem)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var insertMenuItemQuery = MenuItemQueries.Post;

            return await connection.ExecuteScalarAsync<Guid>(insertMenuItemQuery, menuItem);
        }

        public async Task<bool> UpdateMenuItemByExtIdAsync(MenuItem menuItem)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var updateMenuItemQuery = MenuItemQueries.Put;

            var response = await connection.ExecuteAsync(updateMenuItemQuery, menuItem);
            return response > 0;
        }

        public async Task<bool> DeleteMenuItemByExtIdAsync(Guid extId)
        {
            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var deleteMenuItemQuery = MenuItemQueries.Delete;

            var response = await connection.ExecuteAsync(deleteMenuItemQuery, new{ExtId= extId });
            return response > 0;
        }
    }
}
