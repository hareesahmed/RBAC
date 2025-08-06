using Dapper;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Infrastructure.DbConnection;

namespace UserManagement.Infrastructure.Repository
{
    public class ScreenActionRepository : IScreenActionRepository
    {
        private readonly DapperContext _connectionFactory;
        public ScreenActionRepository(DapperContext connectionFactory)=>_connectionFactory = connectionFactory;

        public async Task<IEnumerable<ScreenAction>> GetAllScreenActionsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id,ext_id As ext_id,screen_id as screen_id, screen_action_name as Name, screen_action_code as Code, description as Description,action_type as ActionType, button_text as ButtonText, icon as Icon,is_dangerous as IsDangerous,requires_confirmation as RequiresConfirmation,sort_order as SortOrder,is_active as IsActive,created_at as created_at, updated_at as updated_at FROM manage_users.screen_actions where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<ScreenAction>(query);
        }

        public async  Task<ScreenAction?> GetByIdScreenActionsAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id,ext_id As ext_id,screen_id as screen_id, screen_action_name as Name, screen_action_code as Code, description as Description,action_type as ActionType, button_text as ButtonText, icon as Icon,is_dangerous as IsDangerous,requires_confirmation as RequiresConfirmation,sort_order as SortOrder,is_active as IsActive,created_at as created_at, updated_at as updated_at FROM manage_users.screen_actions WHERE ext_id = @ExtId and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<ScreenAction>(query, new {ExtId = ExtId });
        }

        public async Task<Guid> CreateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
              INSERT INTO manage_users.screen_actions
              (ext_id,screen_id, screen_action_name, screen_action_code, description,action_type, button_text, icon,is_dangerous,requires_confirmation,sort_order,is_active,created_at, updated_at)
              VALUES 
              (@ExtId,@ScreenId, @Name, @Code,@Description,@ActionType,@ButtonText, @Icon,@IsDangerous,@RequiresConfirmation,@SortOrder,@IsActive, @CreatedAt, @UpdatedAt)";

            screenAction.ExtId = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, screenAction);
            return result > 0 ? screenAction.ExtId : Guid.Empty;
        }

        public async Task<bool> UpdateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"Update manage_users.screen_actions Set screen_id=@ScreenId,
                                    screen_action_name=@Name,screen_action_code=@Code,
                                    description=@Description,action_type=@ActionType,
                                    button_text=@ButtonText,icon=@Icon,
                                    is_dangerous=@IsDangerous,
                                    requires_confirmation=@RequiresConfirmation,
                                    sort_order=@SortOrder,is_active=@IsActive,
                                     updated_by=@UpdatedBy,updated_at=@UpdatedAt WHERE ext_id = @ExtId";

            var result = await connection.ExecuteAsync(query, screenAction);
            return result > 0;
        }

        public async Task<bool> DeleteScreenActionsAsync(Guid ExtId)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"Update manage_users.screen_actions Set is_deleted=true,is_active = false
                         WHERE ext_id = @ExtId";
            var result= await connection.ExecuteAsync(query, new {ExtId = ExtId });
            return result > 0;
        }

    }
}
