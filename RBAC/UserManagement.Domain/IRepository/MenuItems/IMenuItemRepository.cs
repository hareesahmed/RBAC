using UserManagement.Domain.Models.Entity;

namespace UserManagement.Domain.IRepository.MenuItems
{
    public interface IMenuItemRepository
    {
        Task<IEnumerable<MenuItem>> GetAllMenuItemAsync();
        Task<MenuItem?> GetMenuItemByExtId(Guid ExtId);
        Task<Guid> CreateMenuItemAsync(MenuItem menuItem);
        Task<bool> UpdateMenuItemByExtIdAsync(MenuItem menuItem);
        Task<bool> DeleteMenuItemByExtIdAsync(Guid ExtId);
    }
}
