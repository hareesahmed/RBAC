using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.Queries
{
    public class GetMenuItemByextIdQuery : IRequest<ResponseEntity<MenuItem>>
    {
        public Guid ExtId { get; set; }

        public GetMenuItemByextIdQuery(Guid extId)
        {
            ExtId = extId;
        }
    }
}
