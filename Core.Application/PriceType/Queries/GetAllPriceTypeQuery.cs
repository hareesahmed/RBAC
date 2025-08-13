using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.PriceType.Queries
{
    public class GetAllPriceTypeQuery : IRequest<ResponseEntity<IEnumerable<PriceTypes>>> { }

}
