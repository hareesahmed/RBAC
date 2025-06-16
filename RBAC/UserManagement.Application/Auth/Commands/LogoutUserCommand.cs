using MediatR;
using UserManagement.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.Commands
{
    public class LogoutUserCommand : IRequest<ResponseEntity<string>>
    {
        public string SessionToken { get; set; } = string.Empty;
    }
}
