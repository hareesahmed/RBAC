using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Application.Resources.Commands;
using UserManagement.Application.Resources.Queries;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdResource(Guid id)
        {
            var resource = await _mediator.Send(new GetByIdResourcesQuery { Id = id });
            return resource == null ? NotFound($"Resource with ID '{id}' not found.") : Ok( resource);
        }
        [HttpPost]
        public async Task<IActionResult> CreateResource([FromBody]CreateResourcesCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdResource), new { id }, new { Message = "Resource created successfully.", Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResource(Guid id, [FromBody] UpdateResourcesCommand command)
        {
            if (id != command.Id) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Resource updatad successfully") : NotFound("Resource not found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResource(Guid id)
        {
            var result = await _mediator.Send(new DeleteResourcesCommand { Id = id });
            return result ? Ok("Resource deleted successfully") : NotFound("Resource not found");
        }
    }
}
