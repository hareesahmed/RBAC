using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository
{
    public interface IScreenActionRepository
    {
        Task<IEnumerable<ScreenAction>> GetAllScreenActionsAsync();
        Task<ScreenAction?> GetByIdScreenActionsAsync(Guid ExtId);
        Task<Guid> CreateScreenActionsAsync(ScreenAction screenAction);
        Task<bool> UpdateScreenActionsAsync(ScreenAction screenAction);
        Task<bool> DeleteScreenActionsAsync(Guid ExtId);
    }
}
