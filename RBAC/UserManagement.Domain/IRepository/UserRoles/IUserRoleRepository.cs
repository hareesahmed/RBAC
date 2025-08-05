using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.UserRoles
{
    public interface IUserRoleRepository
    {
        Task<UserRole> GetUserRoleById(Guid ExtId);
        Task<Guid> InsertUserRoleAsync(UserRole userRole);
        Task<bool> DeleteUserRole(Guid ExtId);
    }
}
