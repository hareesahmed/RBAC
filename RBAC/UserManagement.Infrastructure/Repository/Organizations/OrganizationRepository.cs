using Dapper;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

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
            var getAllOrganizationQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    org_name AS Name,
                    org_code AS Code,
                    domain AS Domain,
                    org_status AS Status,
                    subscription_plan AS SubscriptionPlan,
                    max_users AS MaxUsers,
                    settings::text AS Settings,
                    created_at AS CreatedAt,
                    updated_at AS UpdatedAt,
                    created_by AS CreatedBy,
                    updated_by AS UpdatedBy,
                    screen_id as screenId
                FROM manage_users.organizations 
                WHERE is_deleted = false  and is_active=true
                ORDER BY created_at DESC";

            return await connection.QueryAsync<Organization>(getAllOrganizationQuery);
        }

        public async Task<Organization?> GetOrganizationByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getOrganizationByExtIdQuery = @"
                SELECT 
                    id AS Id,
                    ext_id AS ExtId,
                    org_name AS Name,
                    org_code AS Code,
                    domain AS Domain,
                    org_status AS Status,
                    subscription_plan AS SubscriptionPlan,
                    max_users AS MaxUsers,
                    settings::text AS Settings,
                    created_at AS CreatedAt,
                    updated_at AS UpdatedAt,
                    created_by AS CreatedBy,
                    updated_by AS UpdatedBy,
                    screen_id as screenid
                FROM manage_users.organizations 
                WHERE ext_id = @ExtId AND is_deleted = false and is_active=true";

            return await connection.QueryFirstOrDefaultAsync<Organization>(getOrganizationByExtIdQuery, new { ExtId = extId });
        }

        public async Task<Guid> CreateOrganizationAsync(Organization organization)
        {
            using var connection = _dapperContext.CreateConnection();

            var insertOrganizationQuery = @"
                INSERT INTO manage_users.organizations 
                (ext_id, org_name, org_code, domain, org_status, subscription_plan, max_users, settings, created_at, updated_at, created_by, updated_by,is_active)
                VALUES 
                (@ExtId, @Name, @Code, @Domain, @Status, @SubscriptionPlan, @MaxUsers, @Settings::jsonb, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy,@IsActive)";

            var result = await connection.ExecuteAsync(insertOrganizationQuery, organization);
            return result > 0 ? organization.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateOrganizationByExtIdAsync(Organization organization)
        {
            using var connection = _dapperContext.CreateConnection();

            var updateOrganizationQuery = @"
                UPDATE manage_users.organizations SET 
                    org_name = @Name,
                    org_code = @Code,
                    domain = @Domain,
                    org_status = @Status,
                    subscription_plan = @SubscriptionPlan,
                    max_users = @MaxUsers,
                    settings = @Settings::jsonb,
                    updated_at = @UpdatedAt,
                    updated_by = @UpdatedBy
                WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(updateOrganizationQuery, organization);
            return result > 0;
        }

        public async Task<bool> DeleteOrganizationByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteOrganizationQuery = "UPDATE manage_users.organizations SET is_deleted = true,is_active=false WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(deleteOrganizationQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
