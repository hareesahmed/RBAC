using Core.Application.Countries.Queries;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Countries.QueryHandler
{
    public class GetCountryByExtIdQueryHandler : IRequestHandler<GetCountryByIdQuery, ResponseEntity<Country>>
    {
        private readonly ICountryRepository _countryRepository;
        public GetCountryByExtIdQueryHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<ResponseEntity<Country>> Handle(GetCountryByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Country>();
            try
            {
                var data = await _countryRepository.GetCountryByExtIdAsync(request.extId);
                if (data == null)
                    throw new Exception("Country not found");

                response.Result = data;
                response.StatusCode = StatusCodes.Status200OK;
                response.Success = true;
                response.Message = "Country retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Success = false;
                response.Message = $"Error retrieving Country: {ex.Message}";
            }
            return response;
        }
    }
}
