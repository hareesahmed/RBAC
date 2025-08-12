using Core.Application.ShipmentMode.Commands;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ShipmentMode.CommandHandler
{
    public class DeleteShipmentModeCommandHandler : IRequestHandler<DeleteShipmentModeCommand, ResponseEntity<bool>>
    {
        private readonly IShipmentModeRepository _repository;

        public DeleteShipmentModeCommandHandler(IShipmentModeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteShipmentModeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteShipmentModeByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Shipment Mode deleted successfully." : "Shipment Mode delete failed or not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting Shipment Mode: {ex.Message}"
                };
            }
        }
    }

}
