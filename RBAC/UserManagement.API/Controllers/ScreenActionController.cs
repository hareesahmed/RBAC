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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdScreenAction(Guid id)
        {
            var screenAction = await _mediator.Send(new GetScreenActionByIdQuery { Id = id });
            return screenAction == null ? NotFound($"ScreenAction with ID '{id}' not found.") : Ok(screenAction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScreenAction([FromBody] CreateScreenActionCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdScreenAction), new { id }, new { Message = "ScreenAction Created Successfully.", Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateScreenAction(Guid id, [FromBody] UpdateScreenActionCommand command)
        {
            if (id != command.Id) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("ScreenAction Updated Successfully") : NotFound("ScreenAction not Found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScreenAction(Guid id)
        {
            var result = await _mediator.Send(new DeleteScreenActionCommand { Id = id });
            return result ? Ok("ScreenAction Deleted Successfully") : NotFound("ScreenAction not Found");
        }
    }
}
