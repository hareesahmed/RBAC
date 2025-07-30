using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Application.Resources.Commands;
using UserManagement.Application.Resources.Queries;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ResourcesController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IMediator _mediator;
        public ResourcesController(IMediator mediator)=>_mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> GetAllResource()
        {
            var list = await _mediator.Send(new GetAllResourcesQuery());
            return Ok( list);
        }
        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetByIdResource(Guid ExtId)
        {
            var resource = await _mediator.Send(new GetByIdResourcesQuery { ExtId = ExtId });
            return resource == null ? NotFound($"Resource with ID '{ExtId}' not found.") : Ok( resource);
        }
        [HttpPost]
        public async Task<IActionResult> CreateResource([FromBody]CreateResourcesCommand command)
        {
            var id = await _mediator.Send(command);
            //return CreatedAtAction(nameof(GetByIdResource), new { id = id }, new { Message = "Resource created successfully.", Id = id });
            return Ok(new
            {
                message = "Resource created successfully.",
                Id = id
            });
        }

        [HttpPut("{ExtId}")]
        public async Task<IActionResult> UpdateResource(Guid ExtId, [FromBody] UpdateResourcesCommand command)
        {
            if (ExtId != command.ExtId) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Resource updatad successfully") : NotFound("Resource not found");
        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> DeleteResource(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteResourcesCommand { ExtId = ExtId });
            return result ? Ok("Resource deleted successfully") : NotFound("Resource not found");
        }
    }
}
