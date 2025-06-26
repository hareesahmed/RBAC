using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.Organizations
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DapperContext _connectionFactory;

        public OrganizationRepository(DapperContext connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Organization>> GetAllOrganizationAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id as Id, ext_id AS ExtId, org_name AS Name, org_code AS Code, domain AS Domain, " +
				"org_status AS Status, subscription_plan AS SubscriptionPlan, max_users AS MaxUsers, settings," +
                " created_at AS CreatedAt, updated_at AS UpdatedAt, created_by AS CreatedBy, updated_by AS UpdatedBy" +
                " FROM manage_users.organizations where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<Organization>(query);
        }
        public async Task<Organization?> GetByIdOrganizationAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id as Id, ext_id AS ExtId, org_name AS Name, org_code AS Code, domain AS Domain, " +
				"org_status AS Status, subscription_plan AS SubscriptionPlan, max_users AS MaxUsers, settings," +
				" created_at AS CreatedAt, updated_at AS UpdatedAt, created_by AS CreatedBy, updated_by AS UpdatedBy" +
				" FROM FROM manage_users.organizations WHERE ext_id = @ExtId and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<Organization>(query, new {ExtId = ExtId });
        }
        public async Task<Guid> CreateOrganizationAsync(Organization organization)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
                INSERT INTO manage_users.organizations 
                (ext_id, org_name, org_code, domain, org_status, subscription_plan, max_users, settings, created_at, updated_at, created_by, updated_by)
                VALUES 
                (@ExtId, @Name, @Code, @Domain, @Status, @SubscriptionPlan, @MaxUsers, @Settings::jsonb, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy)";

            organization.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, organization);
            return result > 0 ? organization.ExtId : Guid.Empty;
        }
        public async Task<bool> UpdateOrganizationAsync(Organization organization)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
                    UPDATE manage_users.organizations SET 
                        org_name = @Name,
                        org_code = @Code,
                        domain = @Domain,
                        org_status = @Status,
                        subscription_plan = @SubscriptionPlan,
                        max_users = @MaxUsers,
                        settings = @Settings::jsonb,
                        UpdatedAt = @UpdatedAt,
                        UpdatedBy = @UpdatedBy
                    WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(query, organization);
            return result > 0;
        }
        public async Task<bool> DeleteOrganizationAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "UPDATE manage_users.organizations SET is_deleted = true WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(query, new {ExtId = ExtId });
            return result > 0;
        }


    }
}
