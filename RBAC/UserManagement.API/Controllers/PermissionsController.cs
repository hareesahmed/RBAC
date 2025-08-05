using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PermissionsController> _logger;

        public PermissionsController(IMediator mediator, ILogger<PermissionsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllPermissions")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<Permission>>>> GetAllPermissions()
        {
            var result = await _mediator.Send(new GetAllPermissionsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetPermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<Permission?>>> GetByIdPermissions([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetByExtIdPermissionQuery { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreatePermission")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreatePermissions([FromBody] CreatePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdatePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdatePermissions([FromQuery] Guid ExtId, [FromBody] UpdatePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeletePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeletePermissions([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeletePermissionCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
