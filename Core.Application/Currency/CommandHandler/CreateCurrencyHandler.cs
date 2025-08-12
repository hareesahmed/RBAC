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
    public class CreateCurrencyHandler : IRequestHandler<CreateCurrencyCommand, ResponseEntity<Guid>>
    {
        private readonly ICurrencyRepository _repository;
        public CreateCurrencyHandler(ICurrencyRepository repository) => _repository = repository;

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
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                var id = await _repository.CreateCurrencyAsync(entity);
                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Currency created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating Currency: {ex.Message}"
                };
            }
        }
    }
}
