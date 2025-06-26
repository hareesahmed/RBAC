using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Application.Screens.Commands;
using UserManagement.Application.Screens.Queries;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreenActionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public ScreenActionController(IMediator mediator) =>
            _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAllScreenAction()
        {
            var list = await _mediator.Send(new GetAllScreenActionQuery());
            return Ok(list);
        }

        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetByIdScreenAction(Guid ExtId)
        {
            var screenAction = await _mediator.Send(new GetScreenActionByIdQuery { ExtId = ExtId });
            return screenAction == null ? NotFound($"ScreenAction with ID '{ExtId}' not found.") : Ok(screenAction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScreenAction([FromBody] CreateScreenActionCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdScreenAction), (id), new { Message = "ScreenAction Created Successfully.", Id = id });
        }

        [HttpPut("{ExtId}")]
        public async Task<IActionResult> UpdateScreenAction(Guid ExtId, [FromBody] UpdateScreenActionCommand command)
        {
            if (ExtId != command.ExtId) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("ScreenAction Updated Successfully") : NotFound("ScreenAction not Found");
        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> DeleteScreenAction(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteScreenActionCommand { ExtId = ExtId });
            return result ? Ok("ScreenAction Deleted Successfully") : NotFound("ScreenAction not Found");
        }
    }
}
