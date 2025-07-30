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
    public class CreatePriceTypeCommandHandler : IRequestHandler<CreatePriceTypeCommand, ResponseEntity<int>>
    {
        private readonly IPriceTypeRepository _repository;

        public CreatePriceTypeCommandHandler(IPriceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreatePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var priceType = new PriceTypes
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
                    CreatedAt = DateTime.UtcNow,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var id = await _repository.CreatePriceTypeAsync(priceType);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = id > 0 ? 201 : 400,
                    Success = id > 0,
                    Message = id > 0 ? "Price type created successfully." : "Failed to create price type."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating price type: {ex.Message}"
                };
            }
        }
    }
}
