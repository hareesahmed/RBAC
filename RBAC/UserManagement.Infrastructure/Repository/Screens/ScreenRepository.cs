using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Repository
{
    public class ScreenRepository : IScreenRepository
    {
        private readonly DapperContext _connectionFactory;
        public ScreenRepository(DapperContext connectionFactory)=>
            _connectionFactory = connectionFactory;

        public async Task<IEnumerable<Screen>> GetAllScreensAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id as Id ,microservice_id as MicroServiceId, screen_name as Name, screen_code as Code, display_name as DisplayName, description as Description , screen_type as ScreenType, route_path as RoutePath,parent_screen_id as ParentScreenId,icon as Icon ,sort_order as SortOrder,is_menu_item as IsMenuItem,is_active as IsActive,metadata as Metadata,created_at as created_at, updated_at as updated_at, created_by as created_by, updated_by as updated_by FROM manage_users.screens where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<Screen>(query);
        }

        public async  Task<Screen?> GetByIdScreensAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT ext_id As ext_id,microservice_id as MicroServiceId, screen_name as Name, screen_code as Code, display_name as DisplayName, description as Description, screen_type as ScreenType, route_path as RoutePath, parent_screen_id as ParentScreenId,icon as Icon,sort_order as SortOrder,is_menu_item as IsMenuItem,is_active  as IsActive,metadata as Metadata,created_at as created_at, updated_at  as updated_at, created_by as created_by, updated_by as updated_by FROM manage_users.screens WHERE ext_id = @ExtId and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<Screen>(query, new {ExtId = ExtId });
        }

        public async Task<Guid> CreateScreensAsync(Screen screen)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
              INSERT INTO manage_users.screens 
              (ext_id ,microservice_id , screen_name , screen_code , display_name , description , screen_type , route_path , parent_screen_id ,icon ,sort_order ,is_menu_item ,is_active,metadata ,created_at , updated_at, created_by , updated_by )
              VALUES 
              (@ExtId,@MicroserviceId, @Name, @Code, @DisplayName,@Description,@ScreenType,@RoutePath, @ParentScreenId,@Icon,@SortOrder,@IsMenuItem,@IsActive,@Metadata::jsonb, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy)";

            screen.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, screen);
            return result > 0 ? screen.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateScreensAsync(Screen screen)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
          UPDATE manage_users.screens SET 
              microservice_id = @MicroserviceId,
              screen_name=@Name,
              screen_code = @Code,
              display_name = @DisplayName,
              description = @Description,
              screen_type = @ScreenType,
              route_path = @RoutePath,
              parent_screen_id = @ParentScreenId,
              icon=@Icon,
              sort_order=@SortOrder,
              is_menu_item=@IsMenuItem,
              is_active=@IsActive,   
              metadata=@Metadata::jsonb,
              updated_at = @UpdatedAt,
             updated_by = @UpdatedBy
            WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(query, screen);
            return result > 0;
        }

        public async Task<bool> DeleteScreensAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "UPDATE manage_users.screens SET is_deleted = true WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(query, new {ExtId = ExtId });
            return result > 0;
        }

    }
}
