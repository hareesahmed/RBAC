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
    public class GetAllDiscountsQueryHandler : IRequestHandler<GetAllDiscountsQuery, ResponseEntity<IEnumerable<Discounts>>>
    {
        private readonly IDiscountRepository _repository;

        public GetAllDiscountsQueryHandler(IDiscountRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<Discounts>>> Handle(GetAllDiscountsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var discounts = await _repository.GetAllDiscountsAsync();

                return new ResponseEntity<IEnumerable<Discounts>>
                {
                    Result = discounts,
                    StatusCode = 200,
                    Success = true,
                    Message = "Discounts retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Discounts>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving discounts: {ex.Message}"
                };
            }
        }
    }

}
