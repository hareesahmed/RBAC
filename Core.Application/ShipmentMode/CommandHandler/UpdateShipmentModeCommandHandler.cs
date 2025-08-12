using Core.Application.ShipmentMode.Commands;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ShipmentMode.CommandHandler
{
    public class UpdateShipmentModeCommandHandler : IRequestHandler<UpdateShipmentModeCommand, ResponseEntity<bool>>
    {
        private readonly IShipmentModeRepository _repository;

        public UpdateShipmentModeCommandHandler(IShipmentModeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateShipmentModeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ShipmentModes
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

                var result = await _repository.UpdateShipmentModeByExtIdAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Shipment Mode updated successfully." : "Shipment Mode update failed or not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating Shipment Mode: {ex.Message}"
                };
            }
        }
    }

}
