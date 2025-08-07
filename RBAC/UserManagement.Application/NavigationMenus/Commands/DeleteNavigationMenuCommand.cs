using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class DeleteNavigationMenuCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }

        public DeleteNavigationMenuCommand(Guid extId) => ExtId = extId;
    }
}
