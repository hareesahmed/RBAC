using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Currencies.Command
{
    public class DeleteCurrencyCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
