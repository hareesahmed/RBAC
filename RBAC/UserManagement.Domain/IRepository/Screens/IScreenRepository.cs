using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Domain.IRepository
{
    public interface IScreenRepository
    {
        Task<IEnumerable<Screen>> GetAllScreensAsync();
        Task<Screen?> GetScreensByExtIdAsync(Guid ExtId);
        Task<Guid> CreateScreensAsync(Screen screen);
        Task<bool> UpdateScreensAsync(Screen screen);
        Task<bool> DeleteScreensByExtIdAsync(Guid ExtId);
    }
}
