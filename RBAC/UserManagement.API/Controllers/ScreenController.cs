using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Screens.Commands;
using UserManagement.Application.Screens.Queries;
using UserManagement.Application.Screens.QueryHandlers;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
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

        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetByIdScreen(Guid ExtId)
        {
            var Screen = await _mediator.Send(new GetScreenByIdQuery { ExtId = ExtId });
            return Screen == null ? NotFound($"Screen with ID '{ExtId}' not found.") : Ok(Screen);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScreen([FromBody] CreateScreenCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdScreen), (id), new { Message = "Screen Created Successfully.", Id = id });
        }

        [HttpPut("{ExtId}")]
        public async Task<IActionResult> UpdateScreen(Guid ExtId, [FromBody] UpdateScreenCommand command)
        {
            if (ExtId != command.ExtId) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Screen Updated Successfully") : NotFound("Screen not Found");
        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> DeleteScreen(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteScreenCommand { ExtId = ExtId });
            return result ? Ok("Screen Deleted Successfully") : NotFound("Screen not Found");
        }

    }
}
