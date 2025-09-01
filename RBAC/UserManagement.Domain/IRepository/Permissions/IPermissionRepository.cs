using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Permissions
{
    public interface IPermissionRepository
    {
        Task<Permission?> GetPermissionByExtIdAsync(Guid ExtId);
        Task<IEnumerable<Permission>> GetAllPermissionsAsync();
        Task<Guid> CreatePermissionAsync(Permission permission);
        Task<bool> UpdatePermissionByExtIdAsync(Permission permission);
        Task<bool> DeletePermissionByExtIdAsync(Guid ExtId);
    }

}
