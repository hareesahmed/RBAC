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
        Task<IEnumerable<NavigationMenu>> GetAllNavigationMenuAsync();
        Task<NavigationMenu> GetNavigationMenuByExtIdAsync(Guid ExtId);
        Task<Guid> CreateNavigationMenuAsync(NavigationMenu menuItem);
        Task<bool> UpdateNavigationMenuByExtIdAsync(NavigationMenu menuItem);
        Task<bool> DeleteNavigationMenuByExtIdAsync(Guid ExtId);

    }
}
