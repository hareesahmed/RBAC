using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Currencies.Queries
{
    public record GetCurrencyByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<Currency>>;
}
