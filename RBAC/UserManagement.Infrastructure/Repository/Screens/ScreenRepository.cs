using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository
{
    public class ScreenRepository : IScreenRepository
    {
        private readonly DapperContext _dapperContext;
        public ScreenRepository(DapperContext dapperContext)=>
            _dapperContext = dapperContext;

        public async Task<IEnumerable<Screen>> GetAllScreensAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            var getAllScreenQuery = ScreenQueries.GetAll;

            return await connection.QueryAsync<Screen>(getAllScreenQuery);
        }

        public async  Task<Screen?> GetScreensByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getByIdScreenQuery = ScreenQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<Screen>(getByIdScreenQuery, new {ExtId = extId });
        }

        public async Task<Guid> CreateScreensAsync(Screen screen)
        {
            using var connection = _dapperContext.CreateConnection();

            var createScreenQuery = ScreenQueries.Post;

            var result = await connection.ExecuteAsync(createScreenQuery, screen);
            return result > 0 ? screen.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateScreensAsync(Screen screen)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateScreenQuery = ScreenQueries.Put;

            var result = await connection.ExecuteAsync(updateScreenQuery, screen);
            return result > 0;
        }

        public async Task<bool> DeleteScreensByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var deleteScreenQuery = ScreenQueries.Delete;

            var result = await connection.ExecuteAsync(deleteScreenQuery, new {ExtId = extId });
            return result > 0;
        }

    }
}
