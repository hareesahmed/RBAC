using Core.Application.Currencies.Command;
using Core.Domain.Models.Common;
using IRepository.Currencies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Currencies.CommandHandler
{
    public class DeleteCurrencyHandler : IRequestHandler<DeleteCurrencyCommand, ResponseEntity<bool>>
    {
        private readonly ICurrencyRepository _repository;
        public DeleteCurrencyHandler(ICurrencyRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _repository.DeleteCurrencyAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? 200 : 404,
                    Success = success,
                    Message = success ? "Currency deleted successfully" : "Currency not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting Currency: {ex.Message}"
                };
            }
        }
    }
}

