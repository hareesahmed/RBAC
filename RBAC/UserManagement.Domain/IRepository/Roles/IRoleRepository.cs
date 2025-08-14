using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Domain.IRepository.Roles
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllRole();
        Task<Role?> GetRoleByExtId(Guid extId);
        Task<Guid> CreateRoleAsync(Role role);
        Task<bool> UpdateRoleAsync(Role role);
        Task<bool> DeleteRoleByExtId(Guid ExtId);
        Task<ResponseEntity<List<string>>> GetRoleByUserName(string UserName);
    }
}
