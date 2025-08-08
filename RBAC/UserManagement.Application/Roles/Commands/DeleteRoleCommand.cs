using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Commands
{
    public class DeleteRoleCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
