using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.Commands
{
    public class CreateNavigationMenuCommand : IRequest<ResponseEntity<Guid>>
    {
        public int OrganizationId { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? MenuType { get; set; }
    }
}
