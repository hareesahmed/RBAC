using Core.Application.Discount.Commands;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Discount.CommandHandlers
{
    public class UpdateDiscountCommandHandler : IRequestHandler<UpdateDiscountCommand, ResponseEntity<bool>>
    {
        private readonly IDiscountRepository _repository;

        public UpdateDiscountCommandHandler(IDiscountRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var discount = new Discounts
                {
                    ExtId = request.ExtId,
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
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _repository.UpdateDiscountByExtIdAsync(discount);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 400,
                    Success = result,
                    Message = result ? "Discount updated successfully." : "Failed to update discount."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating discount: {ex.Message}"
                };
            }
        }
    }
}
