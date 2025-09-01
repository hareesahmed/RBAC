using Dapper;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Microservices
{
    public class MicroserviceRepository : IMicroserviceRepository
    {
        private readonly DapperContext _dapperContext;
        public MicroserviceRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task CreateMicroserviceAsync(Microservice microservice)
        {
            var insertMicroserviceQuery = MicroserviceQueries.Post;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            await connection.ExecuteAsync(insertMicroserviceQuery, microservice);
        }

        public async Task<List<Microservice>> GetAllMicroserviceAsync()
        {
            var getAllMicroserviceQuery = MicroserviceQueries.GetAll;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.QueryAsync<Microservice>(getAllMicroserviceQuery);
            return result.ToList();
        }

        public async Task<Microservice?> GetMicroserviceByExtIdAsync(Guid extId)
        {
            var getMicroserviceByExtIdQuery = MicroserviceQueries.GetByExtId;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            return await connection.QueryFirstOrDefaultAsync<Microservice>(getMicroserviceByExtIdQuery, new { ExtId = extId });
        }

        public async Task<bool> UpdateMicroserviceByExtIdAsync(Microservice microservice)
        {
            var updateMicroserviceQuery = MicroserviceQueries.Put;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(updateMicroserviceQuery, microservice);
            return result > 0;
        }

        public async Task<bool> DeleteMicroserviceAsync(Guid extId)
        {
           var deleteMicroserviceQuery = MicroserviceQueries.Delete;
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            var result = await connection.ExecuteAsync(deleteMicroserviceQuery, new { ExtId = extId });
            return result > 0;
        }
    }

}
