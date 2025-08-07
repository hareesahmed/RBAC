using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.Queries
{
    public class GetAllMenuItemsQuery : IRequest<ResponseEntity<IEnumerable<MenuItem>>> { }
}
