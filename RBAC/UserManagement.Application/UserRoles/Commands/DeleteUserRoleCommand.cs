using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.UserRoles.Commands
{
    public class DeleteUserRoleCommand : IRequest<bool>
    {
        public Guid ExtId { get; set; }
        public DeleteUserRoleCommand(Guid ExtId)
        {
            this.ExtId = ExtId;
        }
    }
}
