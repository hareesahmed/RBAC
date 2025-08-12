using Core.Application.Countries.Queries;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Countries.QueryHandler
{
    public class GetCountryByIdQueryHandler : IRequestHandler<GetCountryByIdQuery, ResponseEntity<Country>>
    {
        private readonly ICountryRepository _repository;

        public GetCountryByIdQueryHandler(ICountryRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<Country>> Handle(GetCountryByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Country>();
            try
            {
                var data = await _repository.GetCountryByExtIdAsync(request.extId);

                if (data == null)
                    throw new Exception("Country not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Country retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving Country: {ex.Message}";
            }
            return response;
        }
    }
}
