using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Middleware.JWTMiddleware.Services
{
    public interface IAuthorizationService
    {
        Task<bool> HasPermissionAsync(Guid userId, string permission);
        Task<bool> HasRoleAsync(Guid userId, string role);
        Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId);
        Task<IEnumerable<string>> GetUserRolesAsync(Guid userId);
    }
}
