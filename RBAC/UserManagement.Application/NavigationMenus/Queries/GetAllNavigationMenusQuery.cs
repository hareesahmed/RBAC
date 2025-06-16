using MediatR;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.Queries
{
    public class GetAllNavigationMenusQuery : IRequest<IEnumerable<NavigationMenu>>
    {
    }
}
