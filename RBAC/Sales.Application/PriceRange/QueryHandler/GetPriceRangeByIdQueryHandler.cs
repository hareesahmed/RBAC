using MediatR;
using Sales.Application.BusinessTypes.Queries;
using Sales.Application.PriceRange.Queries;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.IRepository.PriceRange;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.PriceRange.QueryHandler
{
    public class GetPriceRangeByIdQueryHandler : IRequestHandler<GetPriceRangeByIdQuery, ResponseEntity<PriceRanges>>
    {
        private readonly IPriceRangeRepository _repository;

        public GetPriceRangeByIdQueryHandler(IPriceRangeRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<PriceRanges>> Handle(GetPriceRangeByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<PriceRanges>();

            try
            {
                var data = await _repository.GetByIdAsync(request.Id);

                if (data == null)
                    throw new Exception("Price Range not found");

                response.Result = data;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "Price Range retrieved successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = $"Error retrieving business type: {ex.Message}";
            }
            return response;
        }
    }
}
