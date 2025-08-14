using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/permissions")]
    [Tags("Permissions")]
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
        public async Task<ActionResult<ResponseEntity<Permission?>>> GetPermissionByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetByExtIdPermissionQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreatePermission")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreatePermission([FromBody] CreatePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdatePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdatePermissionByExtId([FromQuery] Guid extId, [FromBody] UpdatePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeletePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeletePermissionByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeletePermissionCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
