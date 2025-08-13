using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Currencies.QueryHandler
{
    public class GetCurrencyByExtIdHandler : IRequestHandler<GetCurrencyByExtIdQuery, ResponseEntity<Currency>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        public GetCurrencyByExtIdHandler(ICurrencyRepository currencyRepository) => _currencyRepository = currencyRepository;

        public async Task<ResponseEntity<Currency>> Handle(GetCurrencyByExtIdQuery request, CancellationToken cancellationToken)
        {
            var currencyData = await _currencyRepository.GetCurrencyByExtIdAsync(request.ExtId);
            if (currencyData == null)
            {
                return new ResponseEntity<Currency> 
                {
                    Success = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Currency not found"
                };
            }
            return new ResponseEntity<Currency>
            {
                Result =currencyData,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Currency retrived successfully"
            };
        }
    }
}
