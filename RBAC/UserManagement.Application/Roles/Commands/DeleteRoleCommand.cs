using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Roles.Commands
{
    public class DeleteRoleCommand : IRequest<bool>
    {
        public Guid ExtId { get; set; }
        public DeleteRoleCommand(Guid ExtId)
        {
            this.ExtId = ExtId;
        }
    }
}
