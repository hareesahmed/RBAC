using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.Queries
{
    public class GetScreenActionByExtIdQuery : IRequest<ResponseEntity<ScreenAction>>
    {
        public Guid ExtId { get; set; }
    }

}
