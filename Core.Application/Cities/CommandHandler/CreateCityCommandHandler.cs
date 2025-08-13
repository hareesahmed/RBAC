using Core.Application.Cities.Command;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Cities.CommandHandler
{
    public class CreateCityCommandHandler : IRequestHandler<CreateCityCommand, ResponseEntity<Guid>>
    {
        private readonly ICityRepository _cityRepository;
        public CreateCityCommandHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateCityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var city = new City
                {
                    ExtId = Guid.NewGuid(),
                    CustomerId = request.CustomerId,
                    CountryId = request.CountryId,
                    CityId = request.CityId,
                    AdditionalCity1 = request.AdditionalCity1,
                    AdditionalCity2 = request.AdditionalCity2,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = true,
                    IsDeleted = false
                };
                var id = await _cityRepository.CreateCityAsync(city);
                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "City created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating City: {ex.Message}"
                };
            }
        }
    }
}
