using Core.Application.Cities.Queries;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Cities.QueryHandler
{
    public class GetCityByExtIdQueryHandler : IRequestHandler<GetCityByExtIdQuery, ResponseEntity<City>>
    {
        private readonly ICityRepository _cityRepository;
        public GetCityByExtIdQueryHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<ResponseEntity<City>> Handle(GetCityByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var cityData = await _cityRepository.GetCityByExtIdAsync(request.extId);
                return new ResponseEntity<City>
                {
                    Result = cityData,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "City retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<City>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving city: {ex.Message}"
                };
            }
        }
    }
}
