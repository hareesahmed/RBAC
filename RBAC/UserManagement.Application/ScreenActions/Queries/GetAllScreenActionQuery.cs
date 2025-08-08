using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.Queries
{
    public class GetAllScreenActionQuery : IRequest<ResponseEntity<IEnumerable<ScreenAction>>> { }

}
