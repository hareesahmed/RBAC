using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Roles
{
    public interface IRoleRepository
    {
        Task InsertRoleAsync(Role role);
        Task UpdateRoleAsync(Role role);
        Task<IEnumerable<Role>> GetRole();
        Task<Role> GetRoleById(Guid ExtId);
        Task<bool> DeleteRole(Guid ExtId);
    }
}
