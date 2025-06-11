using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.IRepository.Auth
{
    public interface IAuthRepository
    {
        Task<(Guid Id, string PasswordHash)?> GetUserByIdAsync(Guid userId);
        Task UpdatePasswordAsync(Guid userId, string newPasswordHash);
        Task<User> GetActiveUserByUsernameAsync(string username);
        Task<IEnumerable<string>> GetRolesByUserIdAsync(Guid userId);
        Task<Guid> RegisterUserAsync(User user);
        Task UpdateUserVerificationStatusAsync(Guid userId);
        Task<User> GetUserByUsernameAsync(string username);
        Task<UserDto> ValidateUserAsync(string username, string password, string role);
        Task UpdateFailedLoginAsync(Guid userId, int attempts, DateTime? lockUntil);
        Task ResetFailedLoginAsync(Guid userId);
        Task CreateUserSessionAsync(Guid userId, string sessionToken, string? refreshToken);
        Task<bool> InvalidateSessionAsync(string sessionToken);
        Task<bool> UserManagementAuditlog(Guid OrgainzationId, Guid UserId, string Action, string sessionId);

    }
}
