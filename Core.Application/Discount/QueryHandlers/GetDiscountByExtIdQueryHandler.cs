using Core.Application.Discount.Queries;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Discount.QueryHandlers
{
    public class GetDiscountByExtIdQueryHandler : IRequestHandler<GetDiscountByExtIdQuery, ResponseEntity<Discounts>>
    {
        private readonly IDiscountRepository _discountRepository;
        public GetDiscountByExtIdQueryHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<ResponseEntity<Discounts>> Handle(GetDiscountByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var discount = await _discountRepository.GetDiscountByExtIdAsync(request.ExtId);

                if (discount == null)
                {
                    return new ResponseEntity<Discounts>
                    {
                        Result = null,
                        StatusCode = StatusCodes.Status404NotFound,
                        Success = false,
                        Message = "Discount not found."
                    };
                }
                return new ResponseEntity<Discounts>
                {
                    Result = discount,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Discount retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Discounts>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving discount: {ex.Message}"
                };
            }
        }
    }
}
