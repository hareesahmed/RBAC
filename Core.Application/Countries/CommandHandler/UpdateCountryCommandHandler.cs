using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Countries.CommandHandler
{
    public class UpdateCountryCommandHandler : IRequestHandler<UpdateCountryCommand, ResponseEntity<bool>>
    {
        private readonly ICountryRepository _countryRepository;
        public UpdateCountryCommandHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(UpdateCountryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Country
                {
                    ExtId = request.ExtId,
                    CountryId = request.CountryId,
                    DialingCode = request.DialingCode,
                    CurrencyCode = request.CurrencyCode,
                    IsActive = request.IsActive,
                    TimezoneRegion = request.TimezoneRegion,
                    LocaleCode = request.LocaleCode,
                    ScreenId = request.ScreenId,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt=DateTime.UtcNow,
                };
                var result = await _countryRepository.UpdateCountryByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Country updated successfully" : "Country not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating Country: {ex.Message}"
                };
            }
        }
    }
}
