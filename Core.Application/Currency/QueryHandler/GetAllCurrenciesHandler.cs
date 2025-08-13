using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Currencies.QueryHandler
{
    public class GetAllCurrenciesHandler : IRequestHandler<GetAllCurrencyQuery, ResponseEntity<IEnumerable<Currency>>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        public GetAllCurrenciesHandler(ICurrencyRepository currencyRepository) => _currencyRepository = currencyRepository;

        public async Task<ResponseEntity<IEnumerable<Currency>>> Handle(GetAllCurrencyQuery request, CancellationToken cancellationToken)
        {
            
            try
            {
                var data = await _currencyRepository.GetAllCurrencyAsync();
                return new ResponseEntity<IEnumerable<Currency>>
                {
                    Result = data,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Currencies retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Currency>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving Currencies: {ex.Message}"
                };      
            }
        }
    }
}
