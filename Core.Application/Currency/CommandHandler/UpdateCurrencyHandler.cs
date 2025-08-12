using Core.Application.Currencies.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Currencies.CommandHandler
{
    public class UpdateCurrencyHandler : IRequestHandler<UpdateCurrencyCommand, ResponseEntity<bool>>
    {
        private readonly ICurrencyRepository _repository;
        public UpdateCurrencyHandler(ICurrencyRepository repository) => _repository = repository;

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
                var success = await _repository.UpdateCurrencyByExtIdAsync(entity);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? 200 : 400,
                    Success = success,
                    Message = success ? "Currency updated successfully" : "Failed to update"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating Currency: {ex.Message}"
                };
            }
        }
    }
}
