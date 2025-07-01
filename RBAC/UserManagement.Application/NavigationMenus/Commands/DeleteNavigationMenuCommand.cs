using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class DeleteNavigationMenuCommand : IRequest<bool>
    {
        public Guid ExtId { get; set; }

        public DeleteNavigationMenuCommand(Guid ExtId) => this.ExtId = ExtId;
    }
}
