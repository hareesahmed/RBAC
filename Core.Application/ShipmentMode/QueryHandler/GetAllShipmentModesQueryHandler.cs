using Core.Application.ShipmentMode.Queries;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ShipmentMode.QueryHandler
{
    public class GetAllShipmentModesQueryHandler : IRequestHandler<GetAllShipmentModesQuery, ResponseEntity<IEnumerable<ShipmentModes>>>
    {
        private readonly IShipmentModeRepository _repository;

        public GetAllShipmentModesQueryHandler(IShipmentModeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<ShipmentModes>>> Handle(GetAllShipmentModesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetAllShipmentModeAsync();

                return new ResponseEntity<IEnumerable<ShipmentModes>>
                {
                    Result = result,
                    StatusCode = 200,
                    Success = true,
                    Message = "Shipment modes retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<ShipmentModes>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving shipment modes: {ex.Message}"
                };
            }
        }
    }

}
