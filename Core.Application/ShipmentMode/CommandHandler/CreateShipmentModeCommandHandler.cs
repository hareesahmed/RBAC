using Core.Application.ShipmentMode.Commands;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.ShipmentMode.CommandHandler
{
    public class CreateShipmentModeCommandHandler : IRequestHandler<CreateShipmentModeCommand, ResponseEntity<int>>
    {
        private readonly IShipmentModeRepository _shipmentModeRepository;
        public CreateShipmentModeCommandHandler(IShipmentModeRepository shipmentModeRepository)
        {
            _shipmentModeRepository = shipmentModeRepository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateShipmentModeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var createShipment = new ShipmentModes
                {
                    ExtId = Guid.NewGuid(),
                    ModeCode = request.ModeCode,
                    ModeName = request.ModeName,
                    Description = request.Description,
                    Category = request.Category,
                    IsActive = request.IsActive,
                    IsDeleted =false,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _shipmentModeRepository.CreateShipmentModeAsync(createShipment);

                return new ResponseEntity<int>
                {
                    Result = result,
                    StatusCode = result > 0 ? StatusCodes.Status201Created : StatusCodes.Status400BadRequest,
                    Success = result > 0,
                    Message = result > 0 ? "Shipment Mode created successfully." : "Failed to create Shipment Mode."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating Shipment Mode: {ex.Message}"
                };
            }
        }
    }

}
