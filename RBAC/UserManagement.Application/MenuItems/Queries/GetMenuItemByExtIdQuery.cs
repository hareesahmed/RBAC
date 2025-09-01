using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.MenuItems.Queries
{
    public class GetMenuItemByExtIdQuery : IRequest<ResponseEntity<MenuItem>>
    {
        public Guid ExtId { get; set; }

        public GetMenuItemByExtIdQuery(Guid extId)
        {
            ExtId = extId;
        }
    }
}
