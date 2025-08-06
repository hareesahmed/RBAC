using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.Queries
{
    public class GetScreenByExtIdQuery : IRequest<ResponseEntity<Screen>>
    {
        public Guid ExtId { get; set; }
    }
}
