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
    public class CreateCityCommandHandler : IRequestHandler<CreateCityCommand, ResponseEntity<Guid>>
    {
        private readonly ICityRepository _repository;

        public CreateCityCommandHandler(ICityRepository repository)
        {
            _repository = repository;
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
                    CreatedAt = request.CreatedAt,
                    UpdatedAt = request.UpdatedAt,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = true,
                    IsDeleted = false
                };

                var id = await _repository.CreateCityAsync(city);

                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "City created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating City: {ex.Message}"
                };
            }
        }
    }
}
