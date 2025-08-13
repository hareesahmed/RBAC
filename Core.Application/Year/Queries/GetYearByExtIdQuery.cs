using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Years.Queries
{
    public record GetYearByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<Year>>;
}
