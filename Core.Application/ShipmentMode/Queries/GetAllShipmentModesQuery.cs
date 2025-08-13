using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.ShipmentMode.Queries
{
    public record GetAllShipmentModesQuery : IRequest<ResponseEntity<IEnumerable<ShipmentModes>>>
    {
    }

}
