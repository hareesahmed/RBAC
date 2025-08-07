using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/screenaction")]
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
        public async Task<ActionResult<ResponseEntity<ScreenAction?>>> GetScreenActionByExtId([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetScreenActionByIdQuery { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateScreenAction")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateScreenAction([FromBody] CreateScreenActionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreenAction([FromQuery] Guid ExtId, [FromBody] UpdateScreenActionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreenAction([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteScreenActionCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
