using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository
{
    public class ScreenActionRepository : IScreenActionRepository
    {
        private readonly DapperContext _dapperContext;
        public ScreenActionRepository(DapperContext dapperContext)=>_dapperContext = dapperContext;

        public async Task<IEnumerable<ScreenAction>> GetAllScreenActionsAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            var getAllScreenActionQuery = ScreenActionQueries.GetAll;

            return await connection.QueryAsync<ScreenAction>(getAllScreenActionQuery);
        }

        public async  Task<ScreenAction?> GetScreenActionsByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getScreenActionByExtIdQuery = ScreenActionQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<ScreenAction>(getScreenActionByExtIdQuery, new {ExtId = extId });
        }

        public async Task<Guid> CreateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _dapperContext.CreateConnection();

            var createScreenActionQuery = ScreenActionQueries.Post;

            var result = await connection.ExecuteAsync(createScreenActionQuery, screenAction);
            return result > 0 ? screenAction.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateScreenActionQuery = ScreenActionQueries.Put;

            var result = await connection.ExecuteAsync(updateScreenActionQuery, screenAction);
            return result > 0;
        }

        public async Task<bool> DeleteScreenActionsByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var deleteScreenActionQuery = ScreenActionQueries.Delete;

            var result= await connection.ExecuteAsync(deleteScreenActionQuery, new {ExtId = extId });
            return result > 0;
        }

    }
}
