using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Requests;

namespace AuthenticationMiddleware.Services
{
    public interface IAuthorizationService
    {
        Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId);
        Task<IEnumerable<string>> GetUserRolesAsync(Guid extId);
        Task<User> GetUserByIdAsync(Guid UserId);
        Task UpdatePasswordAsync(Guid userId, string newPasswordHash);
        Task<int> RegisterUserAsync(User user);
        Task UpdateUserVerificationStatusAsync(Guid userId);
        Task<User> GetUserByUsernameAsync(string username);
        Task<UserDto> ValidateUserAsync(string username, string password, string role);
        Task UpdateFailedLoginAsync(Guid userId, int attempts, DateTime? lockUntil);
        Task ResetFailedLoginAsync(int userId, Guid extId);
        Task<Guid> CreateUserSessionAsync(int userId, string sessionToken, string? refreshToken);
        Task<bool> RbacAuditlog(int OrgainzationId, int UserId, string Action, int sessionId);
        Task<UserSession?> GetUserSessionAsync(int userId, string accessToken, string refreshToken);
        Task<User> GetActiveUserByUsernameAsync(Guid extId);
    }
}
