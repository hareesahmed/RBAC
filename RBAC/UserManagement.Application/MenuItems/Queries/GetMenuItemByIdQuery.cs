using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.MenuItems.Queries
{
    public class GetMenuItemByIdQuery : IRequest<MenuItem>
    {
        public Guid Id { get; set; }
    }
}
