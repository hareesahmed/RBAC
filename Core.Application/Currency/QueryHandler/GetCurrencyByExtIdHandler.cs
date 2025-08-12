using Core.Application.Currencies.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using IRepository.Currencies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Currencies.QueryHandler
{
    public class GetCurrencyByExtIdHandler : IRequestHandler<GetCurrencyByExtIdQuery, ResponseEntity<Currency>>
    {
        private readonly ICurrencyRepository _repository;
        public GetCurrencyByExtIdHandler(ICurrencyRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Currency>> Handle(GetCurrencyByExtIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetCurrencyByExtIdAsync(request.ExtId);
            if (data == null)
            {
                return new ResponseEntity<Currency> 
                {
                    Success = false,
                    StatusCode = 404,
                    Message = "Currency not found"
                };
            }

            return new ResponseEntity<Currency>
            {
                Result =data,
                StatusCode = 200,
                Success = true,
                Message = "Currency found"
            };
        }
    }
}
