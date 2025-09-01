using Dapper;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Resources
{
    public class ResourcesRepository : IResourcesRepository
    {
        private readonly DapperContext _dapperContext;
        public ResourcesRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<Guid> CreateResourcesAsync(Resource resource)
        {
            var insertResourceQuery = ResourcesQueries.Post;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(insertResourceQuery, resource);
            return result > 0 ? resource.ExtId : Guid.Empty;
        }

        public async Task<List<Resource>> GetAllResourcesAsync()
        {
           var getAllResourceQuery =ResourcesQueries.GetAll;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.QueryAsync<Resource>(getAllResourceQuery);
            return result.ToList();
        }

        public async Task<Resource?> GetResourceByExtIdAsync(Guid extId)
        {
           var  getResourceByExtIdQuery =ResourcesQueries.GetByExtId;
            using var connection = await _dapperContext.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<Resource>(getResourceByExtIdQuery, new { ExtId = extId });
        }

        public async Task<bool> UpdateResourcesByExtIdAsync(Resource resource)
        {
            var updateResourceQuery = ResourcesQueries.Put;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(updateResourceQuery, resource);
            return result > 0;
        }

        public async Task<bool> DeleteResourcesByExtIdAsync(Guid extId)
        {
            var deleteByExtIdQuery = ResourcesQueries.Delete;

            using var connection = await _dapperContext.GetOpenConnectionAsync();

            var result = await connection.ExecuteAsync(deleteByExtIdQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
