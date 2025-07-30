using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
