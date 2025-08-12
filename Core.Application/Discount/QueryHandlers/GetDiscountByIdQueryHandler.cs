using Core.Application.Discount.Queries;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Discount.QueryHandlers
{
    public class GetDiscountByIdQueryHandler : IRequestHandler<GetDiscountByIdQuery, ResponseEntity<Discounts>>
    {
        private readonly IDiscountRepository _repository;

        public GetDiscountByIdQueryHandler(IDiscountRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Discounts>> Handle(GetDiscountByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var discount = await _repository.GetDiscountByExtIdAsync(request.ExtId);

                if (discount == null)
                {
                    return new ResponseEntity<Discounts>
                    {
                        Result = null,
                        StatusCode = 404,
                        Success = false,
                        Message = "Discount not found."
                    };
                }

                return new ResponseEntity<Discounts>
                {
                    Result = discount,
                    StatusCode = 200,
                    Success = true,
                    Message = "Discount retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Discounts>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving discount: {ex.Message}"
                };
            }
        }
    }
}
