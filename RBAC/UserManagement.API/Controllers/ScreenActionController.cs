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
            _logger.LogInformation("Request received to get all screen actions");

            var result = await _mediator.Send(new GetAllScreenActionQuery());

            _logger.LogInformation("Retrieved {Count} screen actions", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<ScreenAction?>>> GetScreenActionByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("Request received to get screen action by ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new GetScreenActionByExtIdQuery { ExtId = extId });

            if (result.Result == null)
                _logger.LogWarning("No screen action found for ExtId: {ExtId}", extId);
            else
                _logger.LogInformation("Screen action retrieved successfully for ExtId: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateScreenAction")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateScreenAction([FromBody] CreateScreenActionCommand command)
        {
            _logger.LogInformation("Request received to create screen action: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Screen action created successfully with ExtId: {ExtId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreenAction([FromQuery] Guid extId, [FromBody] UpdateScreenActionCommand command)
        {
            _logger.LogInformation("Request received to update screen action {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            if (result.Result)
                _logger.LogInformation("Screen action updated successfully: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to update screen action: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenActionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreenAction([FromQuery] Guid extId)
        {
            _logger.LogInformation("Request received to delete screen action: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteScreenActionCommand { ExtId = extId });

            if (result.Result)
                _logger.LogInformation("Screen action deleted successfully: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete screen action: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
