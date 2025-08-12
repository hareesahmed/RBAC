using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Countries.CommandHandler
{
    public class CreateCountryCommandHandler : IRequestHandler<CreateCountryCommand, ResponseEntity<Guid>>
    {
        private readonly ICountryRepository _repository;

        public CreateCountryCommandHandler(ICountryRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var country = new Country
                {
                    ExtId = request.ExtId ?? Guid.NewGuid(),
                    CountryId = request.CountryId,
                    DialingCode = request.DialingCode,
                    CurrencyCode = request.CurrencyCode,
                    IsActive = request.IsActive,
                    TimezoneRegion = request.TimezoneRegion,
                    LocaleCode = request.LocaleCode,
                    ScreenId = request.ScreenId,
                    IsDeleted = request.IsDeleted,
                    CreatedBy = request.CreatedBy,
                    CreatedAt = request.CreatedAt,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = request.UpdatedAt
                };

                var id = await _repository.CreateCountryAsync(country);

                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Country created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating country: {ex.Message}"
                };
            }
        }
    }
}
