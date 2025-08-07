using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
        bool ValidateToken(string token);
        string GenerateEmailVerificationToken(Guid userId);
        Guid? ValidateEmailVerificationToken(string token);
    }
}
