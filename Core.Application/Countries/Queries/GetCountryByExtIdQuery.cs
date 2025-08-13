using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Countries.Queries
{
    public record GetCountryByExtIdQuery(Guid extId) : IRequest<ResponseEntity<Country>>;
}
