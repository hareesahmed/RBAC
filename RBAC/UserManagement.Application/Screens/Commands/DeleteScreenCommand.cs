using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Screens.Commands
{
    public class DeleteScreenCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
