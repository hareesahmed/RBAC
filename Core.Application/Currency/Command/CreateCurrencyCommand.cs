using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Currencies.Command
{
    public class CreateCurrencyCommand : IRequest<ResponseEntity<Guid>>
    {
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRateToBase { get; set; } = 1.00000000M;
        public int? ScreenId { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
