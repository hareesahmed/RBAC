using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Resources.Commands;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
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
        public async Task<ActionResult<ResponseEntity<Resource?>>> GetByIdResource([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetByIdResourcesQuery { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateResource")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateResource([FromBody] CreateResourcesCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateResource([FromQuery] Guid ExtId, [FromBody] UpdateResourcesCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteResourceByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteResource([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteResourcesCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
