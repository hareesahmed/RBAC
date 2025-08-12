using Core.Application.Cities.Command;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Cities.CommandHandler
{
    public class UpdateCityCommandHandler : IRequestHandler<UpdateCityCommand, ResponseEntity<bool>>
    {
        private readonly ICityRepository _repository;

        public UpdateCityCommandHandler(ICityRepository repository)
        {
            _repository = repository;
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
                    CreatedAt = request.CreatedAt,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = request.IsActive,
                    IsDeleted = request.IsDelete
                };

                var result = await _repository.UpdateCityByExtIdAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "City updated successfully" : "City not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating City: {ex.Message}"
                };
            }
        }
    }
}
