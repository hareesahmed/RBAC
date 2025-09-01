using Dapper;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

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

            var getAllNavigationQuery = NavigationMenusQueries.GetAll;

            return await connection.QueryAsync<NavigationMenu>(getAllNavigationQuery);
        }

        public async Task<NavigationMenu> GetNavigationMenuByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getNavigationByExtIdQuery = NavigationMenusQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<NavigationMenu>(getNavigationByExtIdQuery, new {ExtId= extId });
        }

        public async Task<Guid> CreateNavigationMenuAsync(NavigationMenu menu)
        {
            using var connection = _dapperContext.CreateConnection();

            var insertNavigationQuery = NavigationMenusQueries.Post;

           var result= await connection.ExecuteAsync(insertNavigationQuery, menu);
            return result > 0 ? menu.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateNavigationMenuByExtIdAsync(NavigationMenu menu)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateNavigationQuery = NavigationMenusQueries.Put;

            var result = await connection.ExecuteAsync(updateNavigationQuery, menu);
            return result > 0;
        }

        public async Task<bool> DeleteNavigationMenuByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection(); 

            var deleteNavigationQuery = NavigationMenusQueries.Delete; 

            var result = await connection.ExecuteAsync(deleteNavigationQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
