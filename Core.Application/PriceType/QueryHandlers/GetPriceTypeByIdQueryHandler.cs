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
    public class GetPriceTypeByIdQueryHandler : IRequestHandler<GetPriceTypeByIdQuery, ResponseEntity<PriceTypes>>
    {
        private readonly IPriceTypeRepository _repository;

        public GetPriceTypeByIdQueryHandler(IPriceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<PriceTypes>> Handle(GetPriceTypeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var priceType = await _repository.GetPriceTypeByExtIdAsync(request.ExtId);

                if (priceType == null)
                {
                    return new ResponseEntity<PriceTypes>
                    {
                        Result = null,
                        StatusCode = 404,
                        Success = false,
                        Message = "Price type not found."
                    };
                }

                return new ResponseEntity<PriceTypes>
                {
                    Result = priceType,
                    StatusCode = 200,
                    Success = true,
                    Message = "Price type retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<PriceTypes>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving price type: {ex.Message}"
                };
            }
        }
    }
}
