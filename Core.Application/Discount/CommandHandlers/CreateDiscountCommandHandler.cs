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
    public class CreateDiscountCommandHandler : IRequestHandler<CreateDiscountCommand, ResponseEntity<int>>
    {
        private readonly IDiscountRepository _repository;

        public CreateDiscountCommandHandler(IDiscountRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var discount = new Discounts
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
                    CreatedAt = DateTime.UtcNow,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var id = await _repository.CreateDiscountAsync(discount);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = id > 0 ? 201 : 400,
                    Success = id > 0,
                    Message = id > 0 ? "Discount created successfully." : "Failed to create discount."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating discount: {ex.Message}"
                };
            }
        }
    }
}
