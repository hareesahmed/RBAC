using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Resources.Commands;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/resources")]
    [ApiVersion("1.0")]
    [Tags("Resources")]
    public class ResourcesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ResourcesController> _logger;

        public ResourcesController(IMediator mediator, ILogger<ResourcesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllResources")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Resource>>>> GetAllResources()
        {
            _logger.LogInformation("GetAllResources request received");

            var result = await _mediator.Send(new GetAllResourcesQuery());

            _logger.LogInformation("Retrieved {Count} resources", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<Resource?>>> GetResourceByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetResourceByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetResourcesByExtIdQuery { ExtId = extId });

            if (result?.Result == null)
            {
                _logger.LogWarning("No resource found for Id: {ExtId}", extId);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved resource for Id: {ExtId}", extId);
            }

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateResource")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateResource([FromBody] CreateResourcesCommand command)
        {
            _logger.LogInformation("CreateResource request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Resource created successfully with Id: {ResourceId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateResourceByExtId([FromQuery] Guid extId, [FromBody] UpdateResourcesCommand command)
        {
            _logger.LogInformation("UpdateResourceByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Resource updated successfully with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteResourceByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeleteResourceByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteResourcesCommand { ExtId = extId });

            if (result?.Result == true)
                _logger.LogInformation("Resource deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete resource with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
