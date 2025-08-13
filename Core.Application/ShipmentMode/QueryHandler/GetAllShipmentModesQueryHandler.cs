using Core.Application.ShipmentMode.Queries;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.ShipmentMode.QueryHandler
{
    public class GetAllShipmentModesQueryHandler : IRequestHandler<GetAllShipmentModesQuery, ResponseEntity<IEnumerable<ShipmentModes>>>
    {
        private readonly IShipmentModeRepository _shipmentModeRepository;
        public GetAllShipmentModesQueryHandler(IShipmentModeRepository shipmentModeRepository)
        {
            _shipmentModeRepository = shipmentModeRepository;
        }

        public async Task<ResponseEntity<IEnumerable<ShipmentModes>>> Handle(GetAllShipmentModesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _shipmentModeRepository.GetAllShipmentModeAsync();

                return new ResponseEntity<IEnumerable<ShipmentModes>>
                {
                    Result = result,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Shipment modes retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<ShipmentModes>>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving shipment modes: {ex.Message}"
                };
            }
        }
    }

}
