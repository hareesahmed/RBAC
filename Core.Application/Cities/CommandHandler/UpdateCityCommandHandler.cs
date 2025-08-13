using Core.Application.Cities.Command;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Cities.CommandHandler
{
    public class UpdateCityCommandHandler : IRequestHandler<UpdateCityCommand, ResponseEntity<bool>>
    {
        private readonly ICityRepository _cityRepository;
        public UpdateCityCommandHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateCityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new City
                {
                    ExtId = request.ExtId,
                    CustomerId = request.CustomerId,
                    CountryId = request.CountryId,
                    CityId = request.CityId,
                    AdditionalCity1 = request.AdditionalCity1,
                    AdditionalCity2 = request.AdditionalCity2,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = request.IsActive,
                    IsDeleted = request.IsDelete,
                    UpdatedAt = DateTime.UtcNow
                };
                var result = await _cityRepository.UpdateCityByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "City updated successfully" : "City not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating City: {ex.Message}"
                };
            }
        }
    }
}
