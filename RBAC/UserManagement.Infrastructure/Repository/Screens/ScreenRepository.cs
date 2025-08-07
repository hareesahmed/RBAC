using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Repository
{
    public class ScreenRepository : IScreenRepository
    {
        private readonly DapperContext _dapperContext;
        public ScreenRepository(DapperContext dapperContext)=>
            _dapperContext = dapperContext;

        public async Task<IEnumerable<Screen>> GetAllScreensAsync()
        {
            using var connection = _dapperContext.CreateConnection();
            var getAllScreenQuery = "SELECT id as Id,ext_id As ExtId ,microservice_id as MicroServiceId, screen_name as Name, screen_code as Code, display_name as DisplayName, description as Description , screen_type as ScreenType, route_path as RoutePath,parent_screen_id as ParentScreenId,icon as Icon ,sort_order as SortOrder,is_menu_item as IsMenuItem,is_active as IsActive,metadata as Metadata,created_at as created_at, updated_at as updated_at, created_by as created_by, updated_by as updated_by FROM manage_users.screens where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<Screen>(getAllScreenQuery);
        }

        public async  Task<Screen?> GetScreensByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var getByIdScreenQuery = "SELECT id as Id, ext_id As ExtId,microservice_id as MicroServiceId, screen_name as Name, screen_code as Code, display_name as DisplayName, description as Description, screen_type as ScreenType, route_path as RoutePath, parent_screen_id as ParentScreenId,icon as Icon,sort_order as SortOrder,is_menu_item as IsMenuItem,is_active  as IsActive,metadata as Metadata,created_at as created_at, updated_at  as updated_at, created_by as created_by, updated_by as updated_by FROM manage_users.screens WHERE ext_id = @ExtId and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<Screen>(getByIdScreenQuery, new {ExtId = extId });
        }

        public async Task<Guid> CreateScreensAsync(Screen screen)
        {
            using var connection = _dapperContext.CreateConnection();
            var createScreenQuery = @"
              INSERT INTO manage_users.screens 
              (ext_id ,microservice_id , screen_name , screen_code , display_name , description , screen_type , route_path , parent_screen_id ,icon ,sort_order ,is_menu_item ,is_active,metadata ,created_at , updated_at, created_by , updated_by )
              VALUES 
              (@ExtId,@MicroserviceId, @Name, @Code, @DisplayName,@Description,@ScreenType,@RoutePath, @ParentScreenId,@Icon,@SortOrder,@IsMenuItem,@IsActive,@Metadata::jsonb, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy)";

            var result = await connection.ExecuteAsync(createScreenQuery, screen);
            return result > 0 ? screen.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateScreensAsync(Screen screen)
        {
            using var connection = _dapperContext.CreateConnection();
            var updateScreenQuery = @"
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
            var result = await connection.ExecuteAsync(updateScreenQuery, screen);
            return result > 0;
        }

        public async Task<bool> DeleteScreensByExtIdAsync(Guid extId)
        {
            using var connection = _dapperContext.CreateConnection();
            var deleteScreenQuery = "UPDATE manage_users.screens SET is_deleted = true,is_active = false WHERE ext_id = @ExtId";
            var result = await connection.ExecuteAsync(deleteScreenQuery, new {ExtId = extId });
            return result > 0;
        }

    }
}
