using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class CreateNavigationMenuCommand : IRequest<Guid>
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public string MenuType { get; set; }
    }
}
