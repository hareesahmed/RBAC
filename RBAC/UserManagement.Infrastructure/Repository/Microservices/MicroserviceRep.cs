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
    public class MicroserviceRep : IMicroserviceRep
    {
        private readonly DapperContext _dbConnectionFactory;

        public MicroserviceRep(DapperContext dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task AddMicroserviceAsync(Microservice microservice)
        {
            const string sql = @"
        INSERT INTO manage_users.microservices (
            id, name, code, description, base_url, version, is_active,
            health_check_endpoint, documentation_url, created_at, updated_at
        ) VALUES (
            @Id, @Name, @Code, @Description, @BaseUrl, @Version, @IsActive,
            @HealthCheckEndpoint, @DocumentationUrl, @CreatedAt, @UpdatedAt
        );";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            await connection.ExecuteAsync(sql, microservice);
        }

        public async Task<List<Microservice>> GetAllMicroserviceAsync()
        {
            const string sql = @"SELECT * FROM manage_users.microservices ORDER BY created_at DESC";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var result = await connection.QueryAsync<Microservice>(sql);
            return result.ToList();
        }
        public async Task<Microservice?> GetByIdMicroserviceAsync(Guid id)
        {
            const string sql = @"SELECT * FROM manage_users.microservices WHERE id = @Id";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<Microservice>(sql, new { Id = id });
        }

        public async Task<bool> UpdateMicroserviceAsync(Microservice microservice)
        {
            const string sql = @"
                UPDATE manage_users.microservices SET
                    name = @Name,
                    code = @Code,
                    description = @Description,
                    base_url = @BaseUrl,
                    version = @Version,
                    is_active = @IsActive,
                    health_check_endpoint = @HealthCheckEndpoint,
                    documentation_url = @DocumentationUrl,
                    updated_at = @UpdatedAt
                WHERE id = @Id";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, microservice);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteMicroserviceAsync(Guid id)
        {
            const string sql = @"DELETE FROM manage_users.microservices WHERE id = @Id";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
            return rowsAffected > 0;
        }

    }

}
