using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Countries.CommandHandler
{
    public class UpdateCountryCommandHandler : IRequestHandler<UpdateCountryCommand, ResponseEntity<bool>>
    {
        private readonly ICountryRepository _repository;

        public UpdateCountryCommandHandler(ICountryRepository repository)
        {
            _repository = repository;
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
                    UpdatedAt = request.UpdatedAt
                };
                var result = await _repository.UpdateCountryByExtIdAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Country updated successfully" : "Country not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating Country: {ex.Message}"
                };
            }
        }
    }
}
