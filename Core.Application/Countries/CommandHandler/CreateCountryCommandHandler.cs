using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Countries.CommandHandler
{
    public class CreateCountryCommandHandler : IRequestHandler<CreateCountryCommand, ResponseEntity<Guid>>
    {
        private readonly ICountryRepository _countryRepository;
        public CreateCountryCommandHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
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
                    UpdatedBy = request.UpdatedBy,
                };
                var id = await _countryRepository.CreateCountryAsync(country);
                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Country created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating country: {ex.Message}"
                };
            }
        }
    }
}
