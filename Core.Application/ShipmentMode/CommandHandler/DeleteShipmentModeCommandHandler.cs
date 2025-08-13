using Core.Application.ShipmentMode.Commands;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.ShipmentMode.CommandHandler
{
    public class DeleteShipmentModeCommandHandler : IRequestHandler<DeleteShipmentModeCommand, ResponseEntity<bool>>
    {
        private readonly IShipmentModeRepository _shipmentModeRepository;
        public DeleteShipmentModeCommandHandler(IShipmentModeRepository shipmentModeRepository)
        {
            _shipmentModeRepository = shipmentModeRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteShipmentModeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var deleteShipment = await _shipmentModeRepository.DeleteShipmentModeByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = deleteShipment,
                    StatusCode = deleteShipment ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = deleteShipment,
                    Message = deleteShipment ? "Shipment Mode deleted successfully." : "Shipment Mode delete failed or not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Shipment Mode: {ex.Message}"
                };
            }
        }
    }

}
