using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.NavigationMenus
{
    public interface INavigationMenuRepository
    {
        Task<IEnumerable<NavigationMenu>> GetAllAsync();
        Task<NavigationMenu> GetByIdAsync(Guid ExtId);
        Task<Guid> CreateAsync(NavigationMenu menuItem);
        Task<bool> UpdateAsync(NavigationMenu menuItem);
        Task<bool> DeleteAsync(Guid ExtId);

    }
}
