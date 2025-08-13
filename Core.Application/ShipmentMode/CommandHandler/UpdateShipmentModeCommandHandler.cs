using Core.Application.ShipmentMode.Commands;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.ShipmentMode.CommandHandler
{
    public class UpdateShipmentModeCommandHandler : IRequestHandler<UpdateShipmentModeCommand, ResponseEntity<bool>>
    {
        private readonly IShipmentModeRepository _shipmentModeRepository;
        public UpdateShipmentModeCommandHandler(IShipmentModeRepository shipmentModeRepository)
        {
            _shipmentModeRepository = shipmentModeRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateShipmentModeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updateShipment = new ShipmentModes
                {
                    ExtId = request.ExtId,
                    ModeCode = request.ModeCode,
                    ModeName = request.ModeName,
                    Description = request.Description,
                    Category = request.Category,
                    IsActive = request.IsActive,
                    ScreenId = request.ScreenId,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _shipmentModeRepository.UpdateShipmentModeByExtIdAsync(updateShipment);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Shipment Mode updated successfully." : "Shipment Mode update failed or not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating Shipment Mode: {ex.Message}"
                };
            }
        }
    }

}
