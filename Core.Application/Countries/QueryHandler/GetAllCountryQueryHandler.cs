using Core.Application.Countries.Queries;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Countries.QueryHandler
{
    public class GetAllCountryQueryHandler : IRequestHandler<GetAllCountryQuery, ResponseEntity<IEnumerable<Country>>>
    {
        private readonly ICountryRepository _repository;

        public GetAllCountryQueryHandler(ICountryRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<IEnumerable<Country>>> Handle(GetAllCountryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.GetAllCountryAsync();

                return new ResponseEntity<IEnumerable<Country>>
                {
                    Result = data,
                    StatusCode = 200,
                    Success = true,
                    Message = "Country retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Country>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving Country: {ex.Message}"
                };
            }
        }
    }
}
