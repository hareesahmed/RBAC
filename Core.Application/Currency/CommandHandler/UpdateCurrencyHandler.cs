using Core.Application.Currencies.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Currencies.CommandHandler
{
    public class UpdateCurrencyHandler : IRequestHandler<UpdateCurrencyCommand, ResponseEntity<bool>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        public UpdateCurrencyHandler(ICurrencyRepository currencyRepository) => _currencyRepository = currencyRepository;

        public async Task<ResponseEntity<bool>> Handle(UpdateCurrencyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Currency
                {
                    ExtId = request.ExtId,
                    CurrencyCode = request.CurrencyCode,
                    CurrencyName = request.CurrencyName,
                    CurrencySymbol = request.CurrencySymbol,
                    ExchangeRateToBase = request.ExchangeRateToBase,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };
                var success = await _currencyRepository.UpdateCurrencyByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = success,
                    Message = success ? "Currency updated successfully" : "Failed to update"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating Currency: {ex.Message}"
                };
            }
        }
    }
}
