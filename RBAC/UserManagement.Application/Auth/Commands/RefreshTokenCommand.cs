using MediatR;
using UserManagement.Domain.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.Commands
{
    public class RefreshTokenCommand : IRequest<LoginResponse>
    {        
        public string RefreshToken { get; set; } = string.Empty;
        
    }
}
