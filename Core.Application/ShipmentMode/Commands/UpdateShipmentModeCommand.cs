using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.ShipmentMode.Commands
{
    public class UpdateShipmentModeCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public string ModeCode { get; set; }
        public string ModeName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
        public int? ScreenId { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
