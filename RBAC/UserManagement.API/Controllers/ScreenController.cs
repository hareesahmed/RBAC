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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdScreen(Guid id)
        {
            var Screen = await _mediator.Send(new GetScreenByIdQuery { Id = id });
            return Screen == null ? NotFound($"Screen with ID '{id}' not found.") : Ok(Screen);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScreen([FromBody] CreateScreenCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdScreen), new { id }, new { Message = "Screen Created Successfully.", Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateScreen(Guid id, [FromBody] UpdateScreenCommand command)
        {
            if (id != command.Id) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Screen Updated Successfully") : NotFound("Screen not Found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteScreen(Guid id)
        {
            var result = await _mediator.Send(new DeleteScreenCommand { Id = id });
            return result ? Ok("Screen Deleted Successfully") : NotFound("Screen not Found");
        }

    }
}
