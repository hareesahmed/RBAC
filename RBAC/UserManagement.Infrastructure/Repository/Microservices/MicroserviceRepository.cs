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
            ext_id, microservice_name, microservice_code, description, base_url, version, is_active,
            health_check_endpoint, documentation_url, created_at, updated_at
        ) VALUES (
            @ExtId, @Name, @Code, @Description, @BaseUrl, @Version, @IsActive,
            @HealthCheckEndpoint, @DocumentationUrl, @CreatedAt, @UpdatedAt
        );";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            await connection.ExecuteAsync(sql, microservice);
        }

        public async Task<List<Microservice>> GetAllMicroserviceAsync()
        {
            const string sql = @"SELECT ext_id AS ExtId, microservice_name AS Name, microservice_code AS Code, description AS Description, base_url AS BaseUrl, version AS Version,
                                is_active AS IsActive, health_check_endpoint AS HealthCheckEndpoint, documentation_url AS DocumentationUrl, created_at AS CreatedAt,
                                updated_at AS UpdatedAt FROM manage_users.microservices ORDER BY created_at DESC";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var result = await connection.QueryAsync<Microservice>(sql);
            return result.ToList();
        }
        public async Task<Microservice?> GetByIdMicroserviceAsync(Guid ExtId)
        {
            const string sql = @"SELECT ext_id AS ExtId, microservice_name AS Name, microservice_code AS Code, description AS Description, base_url AS BaseUrl, 
                                 version AS Version, is_active AS IsActive, health_check_endpoint AS HealthCheckEndpoint, documentation_url AS DocumentationUrl,
                                 created_at AS CreatedAt, updated_at AS UpdatedAt FROM manage_users.microservices WHERE ext_id = @ExtId";
                

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<Microservice>(sql, new {ExtId = ExtId });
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
                    is_active = @IsActive,
                    health_check_endpoint = @HealthCheckEndpoint,
                    documentation_url = @DocumentationUrl,
                    UpdatedAt = @UpdatedAt
                WHERE ext_id = @ExtId";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, microservice);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteMicroserviceAsync(Guid ExtId)
        {
            const string sql = @"DELETE FROM manage_users.microservices WHERE ext_id = @ExtId";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, new {ExtId = ExtId });
            return rowsAffected > 0;
        }

    }

}
