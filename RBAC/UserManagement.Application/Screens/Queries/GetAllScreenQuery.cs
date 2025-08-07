using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.Queries
{
    public class GetAllScreenQuery : IRequest<ResponseEntity<IEnumerable<Screen>>> { }
}
