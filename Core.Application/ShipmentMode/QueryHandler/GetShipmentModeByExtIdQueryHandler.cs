using Core.Application.ShipmentMode.Queries;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.ShipmentMode.QueryHandler
{
    public class GetShipmentModeByExtIdQueryHandler : IRequestHandler<GetShipmentModeByExtIdQuery, ResponseEntity<ShipmentModes>>
    {
        private readonly IShipmentModeRepository _shipmentModeRepository;
        public GetShipmentModeByExtIdQueryHandler(IShipmentModeRepository shipmentModeRepository)
        {
            _shipmentModeRepository = shipmentModeRepository;
        }

        public async Task<ResponseEntity<ShipmentModes>> Handle(GetShipmentModeByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _shipmentModeRepository.GetShipmentModeByExtIdAsync(request.ExtId);
                if (result == null)
                {
                    return new ResponseEntity<ShipmentModes>
                    {
                        Result = null,
                        StatusCode = StatusCodes.Status404NotFound,
                        Success = false,
                        Message = "Shipment mode not found."
                    };
                }

                return new ResponseEntity<ShipmentModes>
                {
                    Result = result,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Shipment mode retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<ShipmentModes>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving shipment mode: {ex.Message}"
                };
            }
        }
    }

}
