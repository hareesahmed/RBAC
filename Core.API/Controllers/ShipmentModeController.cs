using Core.Application.ShipmentMode.Commands;
using Core.Application.ShipmentMode.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [ApiController]
    [Route("api/v1/shipmentmode")]
    [Tags("Shipment Mode")]
    public class ShipmentModeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ShipmentModeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllShipmentMode")]
        public async Task<IActionResult> GetAllShipmentMode()
        {
            var result = await _mediator.Send(new GetAllShipmentModesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetShipmentModeByExtId")]
        public async Task<IActionResult> GetShipmentModeByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetShipmentModeByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("CreateShipmentMode")]
        public async Task<IActionResult> CreateShipmentMode([FromBody] CreateShipmentModeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("UpdateShipmentModeByExtId")]
        public async Task<IActionResult> UpdateShipmentModeByExtId([FromBody] UpdateShipmentModeCommand command)
        { 
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("DeleteShipmentModeByExtId")]
        public async Task<IActionResult> DeleteShipmentModeByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteShipmentModeCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
