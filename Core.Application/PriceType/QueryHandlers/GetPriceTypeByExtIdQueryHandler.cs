using Core.Application.PriceType.Queries;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.PriceType.QueryHandlers
{
    public class GetPriceTypeByExtIdQueryHandler : IRequestHandler<GetPriceTypeByExtIdQuery, ResponseEntity<PriceTypes>>
    {
        private readonly IPriceTypeRepository _priceTypeRepository;
        public GetPriceTypeByExtIdQueryHandler(IPriceTypeRepository priceTypeRepository)
        {
            _priceTypeRepository = priceTypeRepository;
        }

        public async Task<ResponseEntity<PriceTypes>> Handle(GetPriceTypeByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var priceType = await _priceTypeRepository.GetPriceTypeByExtIdAsync(request.ExtId);
                if (priceType == null)
                {
                    return new ResponseEntity<PriceTypes>
                    {
                        Result = null,
                        StatusCode = StatusCodes.Status404NotFound,
                        Success = false,
                        Message = "Price type not found."
                    };
                }

                return new ResponseEntity<PriceTypes>
                {
                    Result = priceType,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Price type retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<PriceTypes>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving price type: {ex.Message}"
                };
            }
        }
    }
}
