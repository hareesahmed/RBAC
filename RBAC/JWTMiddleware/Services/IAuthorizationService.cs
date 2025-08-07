using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Requests;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services
{
    public interface IAuthorizationService
    {
        Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId);
        Task<IEnumerable<string>> GetUserRolesAsync(Guid userId);
        Task<User> GetUserByIdAsync(Guid UserId);
        Task UpdatePasswordAsync(Guid userId, string newPasswordHash);
        Task<Guid> RegisterUserAsync(User user);
        Task UpdateUserVerificationStatusAsync(Guid userId);
        Task<User> GetUserByUsernameAsync(string username);
        Task<UserDto> ValidateUserAsync(string username, string password, string role);
        Task UpdateFailedLoginAsync(Guid userId, int attempts, DateTime? lockUntil);
        Task ResetFailedLoginAsync(Guid userId);
        Task<Guid> CreateUserSessionAsync(Guid userId, string sessionToken, string? refreshToken);
        Task<bool> RbacAuditlog(Guid OrgainzationId, Guid UserId, string Action, Guid sessionId);
        Task<UserSession?> GetUserSessionAsync(Guid userId, string accessToken, string refreshToken);
        Task<User> GetActiveUserByUsernameAsync(Guid userId);
    }
}
