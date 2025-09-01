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
            _logger.LogInformation("Request received to get all screens");

            var result = await _mediator.Send(new GetAllScreenQuery());

            _logger.LogInformation("Retrieved {Count} screens", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<Screen?>>> GetScreenByExtId(Guid extId)
        {
            _logger.LogInformation("Request received to get screen by ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new GetScreenByExtIdQuery { ExtId = extId });

            if (result.Result == null)
                _logger.LogWarning("No screen found for ExtId: {ExtId}", extId);
            else
                _logger.LogInformation("Screen retrieved successfully for ExtId: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateScreen")]
        public async Task<IActionResult> CreateScreen([FromBody] CreateScreenCommand command)
        {
            _logger.LogInformation("Request received to create screen: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Screen created successfully with ExtId: {ExtId}", result?.Result);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpPut("UpdateScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateScreen(Guid extId, [FromBody] UpdateScreenCommand command)
        {
            _logger.LogInformation("Request received to update screen {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            if (result.Result)
                _logger.LogInformation("Screen updated successfully: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to update screen: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteScreenByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteScreen(Guid extId)
        {
            _logger.LogInformation("Request received to delete screen: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteScreenCommand { ExtId = extId });

            if (result.Result)
                _logger.LogInformation("Screen deleted successfully: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete screen: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
