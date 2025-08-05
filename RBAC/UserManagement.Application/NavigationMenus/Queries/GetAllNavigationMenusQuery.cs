using MediatR;
using UserManagement.Domain.DTO;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Queries
{
    public class GetAllNavigationMenusQuery : IRequest<ResponseEntity<IEnumerable<NavigationMenu>>>
    {
    }
}
