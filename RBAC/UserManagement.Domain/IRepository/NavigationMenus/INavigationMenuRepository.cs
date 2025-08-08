using UserManagement.Domain.Models.Entity;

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
