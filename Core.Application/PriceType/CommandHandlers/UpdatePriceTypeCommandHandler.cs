using Core.Application.PriceType.Commands;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.PriceType.CommandHandlers
{
    public class UpdatePriceTypeCommandHandler : IRequestHandler<UpdatePriceTypeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceTypeRepository _priceTypeRepository;
        public UpdatePriceTypeCommandHandler(IPriceTypeRepository priceTypeRepository)
        {
            _priceTypeRepository = priceTypeRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdatePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updatePriceType = new PriceTypes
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

                var result = await _priceTypeRepository.UpdatePriceTypeByExtIdAsync(updatePriceType);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                    Success = result,
                    Message = result ? "Price type updated successfully." : "Failed to update price type."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating price type: {ex.Message}"
                };
            }
        }
    }
}
