using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Infrastructure.Repository.Microservices
{
    public class MicroserviceRepository : IMicroserviceRepository
    {
        private readonly DapperContext _dbConnectionFactory;

        public MicroserviceRepository(DapperContext dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task AddMicroserviceAsync(Microservice microservice)
        {
            const string sql = @"
            INSERT INTO manage_users.microservices (
                ext_id, microservice_name, microservice_code, description, base_url, version,
                health_check_endpoint, documentation_url, is_active, screen_id,
                is_deleted, created_by, created_at, updated_by, updated_at
            )
            VALUES (
                @ExtId, @Name, @Code, @Description, @BaseUrl, @Version,
                @HealthCheckEndpoint, @DocumentationUrl, @IsActive, @ScreenId,
                false, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt
            );";

            microservice.ExtId = Guid.NewGuid();
            microservice.IsActive = true;
            microservice.CreatedAt = DateTime.UtcNow;
            microservice.UpdatedAt = DateTime.UtcNow;
            microservice.IsDeleted = false;

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            await connection.ExecuteAsync(sql, microservice);
        }

        public async Task<List<Microservice>> GetAllMicroserviceAsync()
        {
            const string sql = @"
            SELECT 
                id AS Id,
                ext_id AS ExtId,
                microservice_name AS Name,
                microservice_code AS Code,
                description AS Description,
                base_url AS BaseUrl,
                version AS Version,
                health_check_endpoint AS HealthCheckEndpoint,
                documentation_url AS DocumentationUrl,
                is_active AS IsActive,
                screen_id AS ScreenId,
                is_deleted AS IsDeleted,
                created_by AS CreatedBy,
                created_at AS CreatedAt,
                updated_by AS UpdatedBy,
                updated_at AS UpdatedAt
            FROM manage_users.microservices
            WHERE is_deleted = false
            ORDER BY created_at DESC";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var result = await connection.QueryAsync<Microservice>(sql);
            return result.ToList();
        }

        public async Task<Microservice?> GetMicroserviceByExtIdAsync(Guid extId)
        {
            const string sql = @"
            SELECT 
                id AS Id,
                ext_id AS ExtId,
                microservice_name AS Name,
                microservice_code AS Code,
                description AS Description,
                base_url AS BaseUrl,
                version AS Version,
                health_check_endpoint AS HealthCheckEndpoint,
                documentation_url AS DocumentationUrl,
                is_active AS IsActive,
                screen_id AS ScreenId,
                is_deleted AS IsDeleted,
                created_by AS CreatedBy,
                created_at AS CreatedAt,
                updated_by AS UpdatedBy,
                updated_at AS UpdatedAt
            FROM manage_users.microservices
            WHERE ext_id = @ExtId AND is_deleted = false";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<Microservice>(sql, new { ExtId = extId });
        }

        public async Task<bool> UpdateMicroserviceAsync(Microservice microservice)
        {
            const string sql = @"
            UPDATE manage_users.microservices SET
                microservice_name = @Name,
                microservice_code = @Code,
                description = @Description,
                base_url = @BaseUrl,
                version = @Version,
                health_check_endpoint = @HealthCheckEndpoint,
                documentation_url = @DocumentationUrl,
                is_active = @IsActive,
                screen_id = @ScreenId,
                updated_by = @UpdatedBy,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId";

            microservice.UpdatedAt = DateTime.UtcNow;

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, microservice);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteMicroserviceAsync(Guid extId)
        {
            const string sql = @"
            UPDATE manage_users.microservices
            SET is_deleted = true,
                is_active = false,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, new
            {
                ExtId = extId,
                UpdatedAt = DateTime.UtcNow
            });

            return rowsAffected > 0;
        }
    }

}
