using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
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

        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetByIdPermissions(Guid ExtId)
        {
            var permission = await _mediator.Send(new GetByIdPermissionQuery { ExtId = ExtId });
            return permission == null ? NotFound($"Permission with ID '{ExtId}' not found.") : Ok(permission);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePermissions([FromBody] CreatePermissionCommand command)
        {
            var id = await _mediator.Send(command);
            //return CreatedAtAction(nameof(GetByIdPermissions), (id), new { Message = "Permission created successfully.", Id = id });
            return Ok(new
            {
                message = "Permission created successfully.",
                Id = id
            });
        }

        [HttpPut("{ExtId}")]
        public async Task<IActionResult> UpdatePermissions(Guid ExtId, [FromBody] UpdatePermissionCommand command)
        {
            if (ExtId != command.ExtId) return BadRequest("Mismatched ID");
            var result = await _mediator.Send(command);
            return result ? Ok("Permission updatad successfully") : NotFound("Permission not found");
        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> DeletePermissions(Guid ExtId)
        {
            var result = await _mediator.Send(new DeletePermissionCommand { ExtId = ExtId });
            return result ? Ok("Permission deleted successfully") : NotFound("Permission not found");
        }

    }
}
