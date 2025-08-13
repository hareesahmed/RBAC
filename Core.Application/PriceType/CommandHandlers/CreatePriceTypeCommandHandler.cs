using Core.Application.PriceType.Commands;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.PriceType.CommandHandlers
{
    public class CreatePriceTypeCommandHandler : IRequestHandler<CreatePriceTypeCommand, ResponseEntity<int>>
    {
        private readonly IPriceTypeRepository _priceTypeRepository;
        public CreatePriceTypeCommandHandler(IPriceTypeRepository priceTypeRepository)
        {
            _priceTypeRepository = priceTypeRepository;
        }

        public async Task<ResponseEntity<int>> Handle(CreatePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var createPriceType = new PriceTypes
                {
                    ExtId = Guid.NewGuid(),
                    ProductOrItem = request.ProductOrItem,
                    Description = request.Description,
                    UoM = request.UoM,
                    GeneralPrice = request.GeneralPrice,
                    CustomerPrice = request.CustomerPrice,
                    LocationPrice = request.LocationPrice,
                    VAT = request.VAT,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    IsDeleted = false,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy
                };
                var result = await _priceTypeRepository.CreatePriceTypeAsync(createPriceType);

                return new ResponseEntity<int>
                {
                    Result = result,
                    StatusCode = result > 0 ? StatusCodes.Status201Created : StatusCodes.Status400BadRequest,
                    Success = result > 0,
                    Message = result > 0 ? "Price type created successfully." : "Failed to create price type."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating price type: {ex.Message}"
                };
            }
        }
    }
}
