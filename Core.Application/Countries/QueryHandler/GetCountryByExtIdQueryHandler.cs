using Core.Application.Countries.Queries;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.AccessControl;

namespace Core.Application.Countries.QueryHandler
{
    public class GetCountryByExtIdQueryHandler : IRequestHandler<GetCountryByExtIdQuery, ResponseEntity<Country>>
    {
        private readonly ICountryRepository _countryRepository;
        public GetCountryByExtIdQueryHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<ResponseEntity<Country>> Handle(GetCountryByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var cityData = await _countryRepository.GetCountryByExtIdAsync(request.extId);
                if (cityData == null)
                    throw new Exception("Country not found");
                return new ResponseEntity<Country>
                {
                    Result = cityData,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Country retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Country>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving Country: {ex.Message}"
                };
            }
        }
    }
}
