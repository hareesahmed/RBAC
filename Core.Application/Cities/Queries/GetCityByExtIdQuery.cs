using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Cities.Queries
{
    public record GetCityByExtIdQuery(Guid extId) : IRequest<ResponseEntity<City>>;
}
