using Core.Application.Cities.Queries;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Cities.QueryHandler
{
    public class GetCityByExtIdQueryHandler : IRequestHandler<GetCityByIdQuery, ResponseEntity<City>>
    {
        private readonly ICityRepository _cityRepository;
        public GetCityByExtIdQueryHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<ResponseEntity<City>> Handle(GetCityByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<City>();
            try
            {
                var data = await _cityRepository.GetCityByExtIdAsync(request.extId);
                if (data == null)
                    throw new Exception("City not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "City retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving city: {ex.Message}";
            }
            return response;
        }
    }
}
