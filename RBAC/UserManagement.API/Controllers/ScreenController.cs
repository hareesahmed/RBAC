using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Screens.Commands;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ScreenController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public ScreenController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllScreen()
        {
            var list = await _mediator.Send(new GetAllScreenQuery());
            return Ok(list);
        }

        [HttpGet("GetScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<Screen?>>> GetScreenByExtId(Guid ExtId)
        {
            var Screen = await _mediator.Send(new GetScreenByExtIdQuery { ExtId = ExtId });
            return Screen == null ? NotFound($"Screen with ID '{ExtId}' not found.") : Ok(Screen);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScreen([FromBody] CreateScreenCommand command)
        {
            var id = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status201Created, id);
        }

        [HttpPut("UpdateScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreen(Guid ExtId, [FromBody] UpdateScreenCommand command)
        {
            if (ExtId != command.ExtId) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreen(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteScreenCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
