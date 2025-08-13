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
            var response = new ResponseEntity<IEnumerable<Currency>>();
            try
            {
                var data = await _currencyRepository.GetAllCurrencyAsync();
                response.Result = data;
                response.StatusCode = StatusCodes.Status200OK;
                response.Success = true;
                response.Message = "Currency retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Success = false;
                response.Message = $"Error retrieving Currency: {ex.Message}";
            }
            return response;
        }
    }
}
