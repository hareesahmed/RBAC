using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Discount.Queries
{
    public class GetDiscountByExtIdQuery : IRequest<ResponseEntity<Discounts>>
    {
        public Guid ExtId { get; set; }
    }
}
