using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.ShipmentMode.Commands
{
    public class DeleteShipmentModeCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; } 
    }

}
