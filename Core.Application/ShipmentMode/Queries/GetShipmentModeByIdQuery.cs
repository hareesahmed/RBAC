using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ShipmentMode.Queries
{
    public record GetShipmentModeByIdQuery : IRequest<ResponseEntity<ShipmentModes>>
    {
        public Guid ExtId { get; set; }
    }

}
