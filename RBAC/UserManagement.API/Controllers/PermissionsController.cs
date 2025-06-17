using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public PermissionsController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllPermissions()
        {
            var list = await _mediator.Send(new GetAllPermissionsQuery());
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdPermissions(Guid id)
        {
            var permission = await _mediator.Send(new GetByIdPermissionQuery { Id = id });
            return permission == null ? NotFound($"Permission with ID '{id}' not found.") : Ok(permission);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePermissions([FromBody] CreatePermissionCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByIdPermissions), new { id }, new { Message = "Permission created successfully.", Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePermissions(Guid id, [FromBody] UpdatePermissionCommand command)
        {
            if (id != command.Id) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Permission updatad successfully") : NotFound("Permission not found");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermissions(Guid id)
        {
            var result = await _mediator.Send(new DeletePermissionCommand { Id = id });
            return result ? Ok("Permission deleted successfully") : NotFound("Permission not found");
        }

    }
}
