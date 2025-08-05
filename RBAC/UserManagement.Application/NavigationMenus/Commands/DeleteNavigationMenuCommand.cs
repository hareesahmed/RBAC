using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class DeleteNavigationMenuCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }

        public DeleteNavigationMenuCommand(Guid extId) => ExtId = extId;
    }
}
