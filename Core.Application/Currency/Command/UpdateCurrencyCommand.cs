using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Currencies.Command
{
    public class UpdateCurrencyCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRateToBase { get; set; } = 1.00000000M;
        public bool IsActive { get; set; }
        public int? ScreenId { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
