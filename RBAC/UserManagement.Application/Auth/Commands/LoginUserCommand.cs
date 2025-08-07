using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.Commands
{
    public class LoginUserCommand : IRequest<ResponseEntity<LoginResponse>>
    {
        
            public string Username { get; set; }
            public string Password { get; set; }
            public string SelectedRole { get; set; }
        
    }
}
