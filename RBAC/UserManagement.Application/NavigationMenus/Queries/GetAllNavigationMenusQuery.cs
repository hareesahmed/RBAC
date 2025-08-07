using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Queries
{
    public class GetAllNavigationMenusQuery : IRequest<ResponseEntity<IEnumerable<NavigationMenu>>>{ }
}
