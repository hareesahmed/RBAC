using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Screens.Commands;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/screen")]
    [ApiVersion("1.0")]
    [Tags("Screen")]
    public class ScreenController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ScreenController> _logger;

        public ScreenController(IMediator mediator, ILogger<ScreenController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllScreen")]
        public async Task<IActionResult> GetAllScreen()
        {
            var result = await _mediator.Send(new GetAllScreenQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<Screen?>>> GetScreenByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetScreenByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateScreen")]
        public async Task<IActionResult> CreateScreen([FromBody] CreateScreenCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPut("UpdateScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreen(Guid extId, [FromBody] UpdateScreenCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreen(Guid extId)
        {
            var result = await _mediator.Send(new DeleteScreenCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
