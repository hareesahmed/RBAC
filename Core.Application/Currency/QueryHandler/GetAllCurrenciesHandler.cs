using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;

namespace Core.Application.Currencies.QueryHandler
{
    public class GetAllCurrenciesHandler : IRequestHandler<GetAllCurrencyQuery, ResponseEntity<IEnumerable<Currency>>>
    {
        private readonly ICurrencyRepository _repository;
        public GetAllCurrenciesHandler(ICurrencyRepository repository) => _repository = repository;

        public async Task<ResponseEntity<IEnumerable<Currency>>> Handle(GetAllCurrencyQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<IEnumerable<Currency>>();
            try
            {
                var data = await _repository.GetAllCurrencyAsync();
                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Currency retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving Currency: {ex.Message}";
            }
            return response;
        }
    }
}
