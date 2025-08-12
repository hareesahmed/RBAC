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
    public class GetShipmentModeByIdQueryHandler : IRequestHandler<GetShipmentModeByIdQuery, ResponseEntity<ShipmentModes>>
    {
        private readonly IShipmentModeRepository _repository;
        public GetShipmentModeByIdQueryHandler(IShipmentModeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<ShipmentModes>> Handle(GetShipmentModeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetShipmentModeByExtIdAsync(request.ExtId);

                if (result == null)
                {
                    return new ResponseEntity<ShipmentModes>
                    {
                        Result = null,
                        StatusCode = 404,
                        Success = false,
                        Message = "Shipment mode not found."
                    };
                }

                return new ResponseEntity<ShipmentModes>
                {
                    Result = result,
                    StatusCode = 200,
                    Success = true,
                    Message = "Shipment mode retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<ShipmentModes>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving shipment mode: {ex.Message}"
                };
            }
        }
    }

}
