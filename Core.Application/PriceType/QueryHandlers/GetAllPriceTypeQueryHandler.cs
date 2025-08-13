using Core.Application.PriceType.Queries;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.PriceType.QueryHandlers
{
    public class GetAllPriceTypeQueryHandler : IRequestHandler<GetAllPriceTypeQuery, ResponseEntity<IEnumerable<PriceTypes>>>
    {
        private readonly IPriceTypeRepository _priceTypeRepository;
        public GetAllPriceTypeQueryHandler(IPriceTypeRepository priceTypeRepository)
        {
            _priceTypeRepository = priceTypeRepository;
        }

        public async Task<ResponseEntity<IEnumerable<PriceTypes>>> Handle(GetAllPriceTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var getPriceTypes = await _priceTypeRepository.GetAllPriceTypesAsync();

                return new ResponseEntity<IEnumerable<PriceTypes>>
                {
                    Result = getPriceTypes,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Price types retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<PriceTypes>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving price types: {ex.Message}"
                };
            }
        }
    }
}
