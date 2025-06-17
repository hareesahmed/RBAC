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
            var query = "SELECT id as Id,screen_id as ScreenId, name as Name, code as Code, description as Description,action_type as ActionType, button_text as ButtonText, icon as Icon,is_dangerous as IsDangerous,requires_confirmation as RequiresConfirmation,sort_order as SortOrder,is_active as IsActive,created_at as CreatedAt, updated_at as UpdatedAt FROM manage_users.screen_actions where is_deleted =false ORDER BY created_at DESC";
            return await connection.QueryAsync<ScreenAction>(query);
        }

        public async  Task<ScreenAction?> GetByIdScreenActionsAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = "SELECT id as Id,screen_id as ScreenId, name as Name, code as Code, description as Description,action_type as ActionType, button_text as ButtonText, icon as Icon,is_dangerous as IsDangerous,requires_confirmation as RequiresConfirmation,sort_order as SortOrder,is_active as IsActive,created_at as CreatedAt, updated_at as UpdatedAt FROM manage_users.screen_actions WHERE id= @Id and is_deleted =false";
            return await connection.QueryFirstOrDefaultAsync<ScreenAction>(query, new { Id = id });
        }

        public async Task<Guid> CreateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"
              INSERT INTO manage_users.screen_actions
              (id,screen_id, name, code, description,action_type, button_text, icon,is_dangerous,requires_confirmation,sort_order,is_active,created_at, updated_at)
              VALUES 
              (@Id,@ScreenId, @Name, @Code,@Description,@ActionType,@ButtonText, @Icon,@IsDangerous,@RequiresConfirmation,@SortOrder,@IsActive, @CreatedAt, @UpdatedAt)";

            screenAction.Id = Guid.NewGuid();
            var result = await connection.ExecuteAsync(query, screenAction);
            return result > 0 ? screenAction.Id : Guid.Empty;
        }

        public async Task<bool> UpdateScreenActionsAsync(ScreenAction screenAction)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"Update manage_users.screen_actions Set screen_id=@ScreenId,
                                    name=@Name,code=@Code,
                                    description=@Description,action_type=@ActionType,
                                    button_text=@ButtonText,icon=@Icon,
                                    is_dangerous=@IsDangerous,
                                    requires_confirmation=@RequiresConfirmation,
                                    sort_order=@SortOrder,is_active=@IsActive,
                                    created_at=@CreatedAt,updated_at=@UpdatedAt where id=@Id";
            var result = await connection.ExecuteAsync(query, screenAction);
            return result > 0;
        }

        public async Task<bool> DeleteScreenActionsAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();
            var query = @"Update manage_users.screen_actions Set is_deleted=true,deleted_at=NOW() where id=@Id";
            var result= await connection.ExecuteAsync(query, new { Id = id });
            return result > 0;
        }

    }
}
