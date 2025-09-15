using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/screenaction")]
    [ApiVersion("1.0")]
    [Tags("Screen Action")]
    public class ScreenActionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ScreenActionController> _logger;

        public ScreenActionController(IMediator mediator, ILogger<ScreenActionController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllScreenActions")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<ScreenAction>>>> GetAllScreenActions()
        {
            var result = await _mediator.Send(new GetAllScreenActionQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<ScreenAction?>>> GetScreenActionByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetScreenActionByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateScreenAction")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateScreenAction([FromBody] CreateScreenActionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreenAction([FromQuery] Guid extId, [FromBody] UpdateScreenActionCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreenAction([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteScreenActionCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
