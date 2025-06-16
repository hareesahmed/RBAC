using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.MenuItems.Commands
{
    public class UpdateMenuItemCommand : IRequest<bool>
    {
        public MenuItem MenuItem { get; set; }
    }
}
