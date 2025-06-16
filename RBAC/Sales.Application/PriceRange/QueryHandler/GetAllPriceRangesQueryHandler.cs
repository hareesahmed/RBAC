using MediatR;
using Sales.Application.PriceRange.Queries;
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
    public class GetAllPriceRangesQueryHandler : IRequestHandler<GetAllPriceRangesQuery, ResponseEntity<IEnumerable<PriceRanges>>>
    {
        private readonly IPriceRangeRepository _repository;

        public GetAllPriceRangesQueryHandler(IPriceRangeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<PriceRanges>>> Handle(GetAllPriceRangesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetAllAsync();
                return new ResponseEntity<IEnumerable<PriceRanges>>
                {
                    Result = result,
                    StatusCode = 200,
                    Success = true,
                    Message = "Price ranges retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<PriceRanges>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving price ranges: {ex.Message}"
                };
            }
        }
    }
}
