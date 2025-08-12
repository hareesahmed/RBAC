using Core.Application.Currencies.Queries;
using Core.Application.Years.Queries;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Infrastructure.IRepository.Years;
using IRepository.Currencies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Years.QueryHandler
{
    public class GetYearByExtIdHandler : IRequestHandler<GetYearByExtIdQuery, ResponseEntity<Year>>
    {
        private readonly IYearRepository _repository;
        public GetYearByExtIdHandler(IYearRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Year>> Handle(GetYearByExtIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetYearByExtIdAsync(request.ExtId);
            if (data == null)
            {
                return new ResponseEntity<Year>
                {
                    Success = false,
                    StatusCode = 404,
                    Message = "Year not found"
                };
            }

            return new ResponseEntity<Year>
            {
                Result = data,
                StatusCode = 200,
                Success = true,
                Message = "Year found"
            };
        }
    }
}
