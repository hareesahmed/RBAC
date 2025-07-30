using Core.Application.ShipmentMode.Commands;
using Core.Application.ShipmentMode.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ShipmentModeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ShipmentModeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipment()
        {
            var result = await _mediator.Send(new GetAllShipmentModesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{extId}")]
        public async Task<IActionResult> GetByIdShipment(Guid extId)
        {
            var result = await _mediator.Send(new GetShipmentModeByIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateShipmentModeCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateShipmentModeCommand command)
        { 
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{extId}")]
        public async Task<IActionResult> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteShipmentModeCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
