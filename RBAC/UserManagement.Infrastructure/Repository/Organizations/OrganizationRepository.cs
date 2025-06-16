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
            var query = "SELECT * FROM manage_users.organizations where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<Organization>(query);
        }
        public async Task<Organization?> GetByIdOrganizationAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT * FROM manage_users.organizations WHERE id= @Id and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<Organization>(query, new { Id = id });
        }
        public async Task<Guid> CreateOrganizationAsync(Organization organization)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
                INSERT INTO manage_users.organizations 
                (id, name, code, domain, status, subscription_plan, max_users, settings, created_at, updated_at, created_by, updated_by)
                VALUES 
                (@Id, @Name, @Code, @Domain, @Status, @SubscriptionPlan, @MaxUsers, @Settings::jsonb, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy)";

            organization.Id = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, organization);
            return result > 0 ? organization.Id : Guid.Empty;
        }
        public async Task<bool> UpdateOrganizationAsync(Organization organization)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
                    UPDATE manage_users.organizations SET 
                        name = @Name,
                        code = @Code,
                        domain = @Domain,
                        status = @Status,
                        subscription_plan = @SubscriptionPlan,
                        max_users = @MaxUsers,
                        settings = @Settings::jsonb,
                        updated_at = @UpdatedAt,
                        updated_by = @UpdatedBy
                    WHERE id = @Id";
            var result = await connection.ExecuteAsync(query, organization);
            return result > 0;
        }
        public async Task<bool> DeleteOrganizationAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "UPDATE manage_users.organizations SET is_deleted = true, deleted_at =  NOW() WHERE id = @Id";
            var result = await connection.ExecuteAsync(query, new { Id = id });
            return result > 0;
        }


    }
}
