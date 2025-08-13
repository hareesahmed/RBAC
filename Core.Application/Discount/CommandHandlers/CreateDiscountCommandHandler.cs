using Core.Application.Discount.Commands;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Discount.CommandHandlers
{
    public class CreateDiscountCommandHandler : IRequestHandler<CreateDiscountCommand, ResponseEntity<int>>
    {
        private readonly IDiscountRepository _discountRepository;
        public CreateDiscountCommandHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var createDiscount = new Discounts
                {
                    ExtId = Guid.NewGuid(),
                    CustomerId = request.CustomerId,
                    ProductId = request.ProductId,
                    Group = request.Group,
                    Company = request.Company,
                    Cash = request.Cash,
                    CreditDiscountPercent = request.CreditDiscountPercent,
                    LessByPercent = request.LessByPercent,
                    RsQty = request.RsQty,
                    DiscountAmount = request.DiscountAmount,
                    CashDiscountPercent = request.CashDiscountPercent,
                    DiscountSelection = request.DiscountSelection,
                    ApprovedBy = request.ApprovedBy,
                    Remarks = request.Remarks,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    IsDeleted = false,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy
                };

                var result = await _discountRepository.CreateDiscountAsync(createDiscount);

                return new ResponseEntity<int>
                {
                    Result = result,
                    StatusCode = result > 0 ? StatusCodes.Status201Created : StatusCodes.Status400BadRequest,
                    Success = result > 0,
                    Message = result > 0 ? "Discount created successfully." : "Failed to create discount."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating discount: {ex.Message}"
                };
            }
        }
    }
}
