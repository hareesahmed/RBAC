using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Repository.Resources
{
    public class ResourcesRepository : IResourcesRepository
    {
        private readonly DapperContext _dbconnection;
        public ResourcesRepository(DapperContext dbconnection)
        {
            _dbconnection = dbconnection;
        }

        public async Task<IEnumerable<Resource>> GetAllResourcesAsync()
        {
            using var connection = _dbconnection.CreateConnection();
            var resource = @"select 
                                    ext_id as ext_id,
                                    microservice_id as MicroserviceId,
                                    screen_id as screen_id,
                                    resource_name as Name,
                                    resource_code as Code,
                                    resource_type as ResourceType,
                                    resource_path as ResourcePath,
                                    http_method as HttpMethod,
                                    description as Description,
                                    is_protected as IsProtected,
                                    parent_resource_id as ParentResourceId,
                                    metadata as Metadata,
                                    created_at as created_at,
                                    updated_at as updated_at
                                    from manage_users.resources where is_deleted =false order by created_at desc";
            return await connection.QueryAsync<Resource>(resource);
        }
        public async Task<Resource?> GetByIdResourcesAsync(Guid ExtId)
        {
            using var connection = _dbconnection.CreateConnection();
            var resource = @"select 
                                    ext_id as ext_id,
                                    microservice_id as MicroserviceId,
                                    screen_id as screen_id,
                                    resource_name as Name,
                                    resource_code as Code,
                                    resource_type as ResourceType,
                                    resource_path as ResourcePath,
                                    http_method as HttpMethod,
                                    description as Description,
                                    is_protected as IsProtected,
                                    parent_resource_id as ParentResourceId,
                                    metadata as Metadata,
                                    created_at as created_at,
                                    updated_at as updated_at
                                    from manage_users.resources WHERE ext_id = @ExtId and is_deleted = false ";
            return await connection.QueryFirstOrDefaultAsync<Resource>(resource, new {ExtId = ExtId });
        }
        public async Task<Guid> CreateResourcesAsync(Resource resource)
        {
            using var connection = _dbconnection.CreateConnection();
            var sql = @"Insert into manage_users.resources(ext_id, microservice_id,screen_id,resource_name,resource_code,resource_type,
                resource_path,http_method,description,is_protected,
                parent_resource_id,metadata,created_at,updated_at) 
                values(@ExtId, @MicroserviceId,@ScreenId,
                @Name,@Code,@ResourceType,@ResourcePath,@HttpMethod,
                @Description,@IsProtected,@ParentResourceId,
                @Metadata::jsonb,@CreatedAt,@UpdatedAt)";
            resource.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(sql, resource);
            return result > 0 ? resource.ExtId : Guid.Empty;
        }
        public async Task<bool> UpdateResourcesAsync(Resource resource)
        {
            using var connection = _dbconnection.CreateConnection();
            const string sql = @"
            UPDATE manage_users.resources
            SET microservice_id = @MicroserviceId,
                screen_id=@ScreenId,
                resource_name = @Name,
                resource_code = @Code,
                resource_type = @ResourceType,
                resource_path = @ResourceType,
                http_method = @HttpMethod,
                description = @Description,
                is_protected= @IsProtected,
                parent_resource_id=@ParentResourceId,
                metadata=@Metadata::jsonb,
                CreatedAt= @CreatedAt,
               UpdatedAt=@UpdatedAt
            WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(sql, resource);
            return result > 0;
        }
        public async Task<bool> DeleteResourcesAsync(Guid ExtId)
        {
            using var connection = _dbconnection.CreateConnection();
            const string sql = @"Update manage_users.resources Set is_deleted =true WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(sql, new {ExtId = ExtId });
            return result > 0;
        }
    }
}
