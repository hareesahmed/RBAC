using Core.Application.Discount.Queries;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Discount.QueryHandlers
{
    public class GetAllDiscountsQueryHandler : IRequestHandler<GetAllDiscountsQuery, ResponseEntity<IEnumerable<Discounts>>>
    {
        private readonly IDiscountRepository _discountRepository;
        public GetAllDiscountsQueryHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<ResponseEntity<IEnumerable<Discounts>>> Handle(GetAllDiscountsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var getAllDiscounts = await _discountRepository.GetAllDiscountsAsync();
                return new ResponseEntity<IEnumerable<Discounts>>
                {
                    Result = getAllDiscounts,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Discounts retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Discounts>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving discounts: {ex.Message}"
                };
            }
        }
    }

}
