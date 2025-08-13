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
            var data = await _currencyRepository.GetCurrencyByExtIdAsync(request.ExtId);
            if (data == null)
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
                Result =data,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Currency retrived successfully"
            };
        }
    }
}
