using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Users.Commands
{
    public class DeleteUserCommand : IRequest
    {
        public Guid ExtId { get; set; }
    }

}
