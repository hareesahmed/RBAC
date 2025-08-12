using Core.Application.PriceType.Commands;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.PriceType.CommandHandlers
{
    public class UpdatePriceTypeCommandHandler : IRequestHandler<UpdatePriceTypeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceTypeRepository _repository;

        public UpdatePriceTypeCommandHandler(IPriceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdatePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var priceType = new PriceTypes
                {
                    ExtId = request.ExtId,
                    ProductOrItem = request.ProductOrItem,
                    Description = request.Description,
                    UoM = request.UoM,
                    GeneralPrice = request.GeneralPrice,
                    CustomerPrice = request.CustomerPrice,
                    LocationPrice = request.LocationPrice,
                    VAT = request.VAT,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _repository.UpdatePriceTypeByExtIdAsync(priceType);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 400,
                    Success = result,
                    Message = result ? "Price type updated successfully." : "Failed to update price type."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating price type: {ex.Message}"
                };
            }
        }
    }
}
