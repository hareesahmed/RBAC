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
            var result = await _mediator.Send(new GetAllResourcesQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<Resource?>>> GetResourceByExtId([FromQuery] Guid extId)
        {

            var result = await _mediator.Send(new GetResourcesByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateResource")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateResource([FromBody] CreateResourcesCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateResourceByExtId([FromQuery] Guid extId, [FromBody] UpdateResourcesCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteResourceByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteResourcesCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
