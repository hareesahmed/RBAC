using Core.Application.Currencies.Command;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Currencies.CommandHandler
{
    public class CreateCurrencyHandler : IRequestHandler<CreateCurrencyCommand, ResponseEntity<Guid>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        public CreateCurrencyHandler(ICurrencyRepository currencyRepository) => _currencyRepository = currencyRepository;

        public async Task<ResponseEntity<Guid>> Handle(CreateCurrencyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Currency
                {
                    ExtId = Guid.NewGuid(),
                    CurrencyCode = request.CurrencyCode,
                    CurrencyName = request.CurrencyName,
                    CurrencySymbol = request.CurrencySymbol,
                    ExchangeRateToBase = request.ExchangeRateToBase,
                    IsActive = true,
                    ScreenId = request.ScreenId,
                    IsDeleted = false,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                };
                var id = await _currencyRepository.CreateCurrencyAsync(entity);
                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Currency created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating Currency: {ex.Message}"
                };
            }
        }
    }
}
