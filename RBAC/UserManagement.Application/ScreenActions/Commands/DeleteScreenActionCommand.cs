using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.ScreenActions.Commands
{
    public class DeleteScreenActionCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }

}
