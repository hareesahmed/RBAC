using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Queries
{
    public class GetNavigationMenuByExtIdQuery : IRequest<ResponseEntity<NavigationMenu?>>
    {
        public Guid ExtId { get; set; }
        public GetNavigationMenuByExtIdQuery(Guid extId) => ExtId = extId;
    }
}
