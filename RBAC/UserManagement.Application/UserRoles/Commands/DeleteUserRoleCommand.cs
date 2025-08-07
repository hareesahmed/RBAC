using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.UserRoles.Commands
{
    public class DeleteUserRoleCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
