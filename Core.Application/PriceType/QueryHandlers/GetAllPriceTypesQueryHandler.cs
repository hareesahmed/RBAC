using Core.Application.PriceType.Queries;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.PriceType.QueryHandlers
{
    public class GetAllPriceTypesQueryHandler : IRequestHandler<GetAllPriceTypesQuery, ResponseEntity<IEnumerable<PriceTypes>>>
    {
        private readonly IPriceTypeRepository _repository;

        public GetAllPriceTypesQueryHandler(IPriceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<PriceTypes>>> Handle(GetAllPriceTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var priceTypes = await _repository.GetAllPriceTypesAsync();

                return new ResponseEntity<IEnumerable<PriceTypes>>
                {
                    Result = priceTypes,
                    StatusCode = 200,
                    Success = true,
                    Message = "Price types retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<PriceTypes>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving price types: {ex.Message}"
                };
            }
        }
    }

}
