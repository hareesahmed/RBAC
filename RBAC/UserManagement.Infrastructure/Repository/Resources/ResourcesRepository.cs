using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Infrastructure.Repository.Resources
{
    public class ResourcesRepository : IResourcesRepository
    {
        private readonly DapperContext2 _dbConnectionFactory;

        public ResourcesRepository(DapperContext2 dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<Guid> CreateResourcesAsync(Resource resource)
        {
            const string sql = @"
        INSERT INTO manage_users.resources (
            ext_id, microservice_id, screen_id, resource_name, resource_code, 
            resource_type, resource_path, http_method, description, is_protected, 
            parent_resource_id, metadata, is_active, is_deleted, created_by, 
            created_at, updated_by, updated_at
        ) VALUES (
            @ExtId, @MicroserviceId, @ScreenId, @Name, @Code, 
            @ResourceType, @ResourcePath, @HttpMethod, @Description, @IsProtected, 
            @ParentResourceId, @Metadata::jsonb, true, false, 0, 
            @CreatedAt, 0, @UpdatedAt
        )";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var result = await connection.ExecuteAsync(sql, resource);
            return result > 0 ? resource.ExtId : Guid.Empty;
        }

        public async Task<List<Resource>> GetAllResourcesAsync()
        {
            const string sql = @"
            SELECT id, ext_id AS ExtId, microservice_id AS MicroserviceId, screen_id AS ScreenId,
                   resource_name AS Name, resource_code AS Code, resource_type AS ResourceType,
                   resource_path AS ResourcePath, http_method AS HttpMethod, description AS Description,
                   is_protected AS IsProtected, parent_resource_id AS ParentResourceId,
                   metadata AS Metadata, is_active AS IsActive, created_at AS CreatedAt, updated_at AS UpdatedAt,created_by as createdby
            FROM manage_users.resources
            ORDER BY created_at DESC;";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var result = await connection.QueryAsync<Resource>(sql);
            return result.ToList();
        }

        public async Task<Resource?> GetByIdResourceAsync(Guid extId)
        {
            const string sql = @"
            SELECT id, ext_id AS ExtId, microservice_id AS MicroserviceId, screen_id AS ScreenId,
                   resource_name AS Name, resource_code AS Code, resource_type AS ResourceType,
                   resource_path AS ResourcePath, http_method AS HttpMethod, description AS Description,
                   is_protected AS IsProtected, parent_resource_id AS ParentResourceId,
                   metadata AS Metadata, is_active AS IsActive, created_at AS CreatedAt, updated_at AS UpdatedAt,created_by as createdby
            FROM manage_users.resources
            WHERE ext_id = @ExtId;";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            return await connection.QueryFirstOrDefaultAsync<Resource>(sql, new { ExtId = extId });
        }

        public async Task<bool> UpdateResourcesAsync(Resource resource)
        {
            const string sql = @"
            UPDATE manage_users.resources SET
                microservice_id = @MicroserviceId,
                screen_id = @ScreenId,
                resource_name = @Name,
                resource_code = @Code,
                resource_type = @ResourceType,
                resource_path = @ResourcePath,
                http_method = @HttpMethod,
                description = @Description,
                is_protected = @IsProtected,
                parent_resource_id = @ParentResourceId,
                metadata = @Metadata::jsonb,
                is_active = @IsActive,
                created_at = @CreatedAt,
                updated_at = @UpdatedAt
            WHERE ext_id = @ExtId;";

            resource.UpdatedAt = DateTime.UtcNow;

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, resource);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteResourcesAsync(Guid extId)
        {
            const string sql = @"DELETE FROM manage_users.resources WHERE ext_id = @ExtId;";

            using var connection = await _dbConnectionFactory.GetOpenConnectionAsync();
            var rowsAffected = await connection.ExecuteAsync(sql, new { ExtId = extId });
            return rowsAffected > 0;
        }
    }
}
