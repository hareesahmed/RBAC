using Core.Application.Cities.Queries;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Cities.QueryHandler
{
    public class GetAllCitiesQueryHandler :IRequestHandler<GetAllCitiesQuery,ResponseEntity<IEnumerable<City>>>
    {
        private readonly ICityRepository _cityRepository;
        public GetAllCitiesQueryHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<ResponseEntity<IEnumerable<City>>> Handle(GetAllCitiesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var cityData = await _cityRepository.GetAllCityAsync();
                return new ResponseEntity<IEnumerable<City>>
                {
                    Result = cityData,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Cities retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<City>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving cities: {ex.Message}"
                };
            }
        }
    }
}
