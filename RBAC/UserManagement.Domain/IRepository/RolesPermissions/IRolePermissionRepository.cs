using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.RolesPermissions
{
    public interface IRolePermissionRepository
    {
        Task<Guid> CreateRolePermissionAsync(RolePermission rolePermission);
        Task<IEnumerable<RolePermission>> GetByRoleIdAsync(int roleId);
    }

}
