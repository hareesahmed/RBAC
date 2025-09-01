using Dapper;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.ResourceFiles;

namespace UserManagement.Infrastructure.Repository.Organizations
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DapperContext _dapperContext;
        public OrganizationRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Organization>> GetAllOrganizationAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            var getAllOrganizationQuery = OrganizationQueries.GetAll;

            return await connection.QueryAsync<Organization>(getAllOrganizationQuery);
        }

        public async Task<Organization?> GetOrganizationByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var getOrganizationByExtIdQuery = OrganizationQueries.GetByExtId;

            return await connection.QueryFirstOrDefaultAsync<Organization>(getOrganizationByExtIdQuery, new { ExtId = extId });
        }

        public async Task<Guid> CreateOrganizationAsync(Organization organization)
        {
            using var connection = _dapperContext.CreateConnection();

            var insertOrganizationQuery = OrganizationQueries.Post;

            var result = await connection.ExecuteAsync(insertOrganizationQuery, organization);
            return result > 0 ? organization.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateOrganizationByExtIdAsync(Organization organization)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateOrganizationQuery = OrganizationQueries.Put;

            var result = await connection.ExecuteAsync(updateOrganizationQuery, organization);
            return result > 0;
        }

        public async Task<bool> DeleteOrganizationByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();

            var deleteOrganizationQuery = OrganizationQueries.Delete;

            var result = await connection.ExecuteAsync(deleteOrganizationQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
