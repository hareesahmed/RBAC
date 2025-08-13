using Core.Application.Currencies.Command;
using Core.Domain.Models.Common;
using IRepository.Currencies;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Currencies.CommandHandler
{
    public class DeleteCurrencyHandler : IRequestHandler<DeleteCurrencyCommand, ResponseEntity<bool>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        public DeleteCurrencyHandler(ICurrencyRepository currencyRepository) => _currencyRepository = currencyRepository;

        public async Task<ResponseEntity<bool>> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _currencyRepository.DeleteCurrencyAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = success,
                    Message = success ? "Currency deleted successfully" : "Currency not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Currency: {ex.Message}"
                };
            }
        }
    }
}

