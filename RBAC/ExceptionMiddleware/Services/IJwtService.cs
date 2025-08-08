using System.Security.Claims;
using UserManagement.Domain.Models.Entity;

namespace AuthenticationMiddleware.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user, string roles, IEnumerable<string> permissions);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
        bool ValidateToken(string token);
        string GenerateEmailVerificationToken(int userId);
        int? ValidateEmailVerificationToken(string token);
    }
}
