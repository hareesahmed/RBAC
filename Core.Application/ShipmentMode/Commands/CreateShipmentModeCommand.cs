using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.ShipmentMode.Commands
{
    public class CreateShipmentModeCommand : IRequest<ResponseEntity<int>>
    {
        public string ModeCode { get; set; }
        public string ModeName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; } 
        public bool IsActive { get; set; } = true;
        public int? ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
