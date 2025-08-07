using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Shared.Shared.JWTMiddleware.Auth.Command
{
    public class VerifyEmailCommand : IRequest<bool>
    {
        public string Token { get; set; } = string.Empty;
    }
}
