using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.PriceType.Commands
{
    public class DeletePriceTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
