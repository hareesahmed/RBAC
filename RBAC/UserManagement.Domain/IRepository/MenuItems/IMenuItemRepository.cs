using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.MenuItems
{
    public interface IMenuItemRepository
    {
        Task<IEnumerable<MenuItem>> GetAllAsync();
        Task<MenuItem> GetByExtIdAsync(Guid extId);
        Task<Guid> CreateAsync(MenuItem menuItem);
        Task<bool> UpdateAsync(MenuItem menuItem);
        Task<bool> DeleteAsync(Guid extId);
    }
}
