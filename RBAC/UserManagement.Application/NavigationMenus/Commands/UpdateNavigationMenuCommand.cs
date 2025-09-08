using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class UpdateNavigationMenuCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? MenuType { get; set; }
    }
}
