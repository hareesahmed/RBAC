using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Discount.Commands
{
    public class DeleteDiscountCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
