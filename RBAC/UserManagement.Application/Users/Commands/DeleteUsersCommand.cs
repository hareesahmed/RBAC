using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Users.Commands
{
    public class DeleteUserCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }

}
