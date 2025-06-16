using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.Commands
{
    public class ChangePasswordCommand : IRequest<Unit>
    {
        public string UserName { get; set; } 
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
