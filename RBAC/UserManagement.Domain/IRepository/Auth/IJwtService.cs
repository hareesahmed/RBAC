using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.IRepository.Auth
{
    public interface IJwtService
    {
        string GenerateLoginToken(User user, IEnumerable<string> roles);
        string GenerateEmailVerificationToken(Guid userId);
        Guid? ValidateEmailVerificationToken(string token);
    }
}
