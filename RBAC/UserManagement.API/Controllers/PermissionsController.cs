using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/permissions")]
    [ApiVersion("1.0")]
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
            _logger.LogInformation("GetAllPermissions request received");

            var result = await _mediator.Send(new GetAllPermissionsQuery());

            _logger.LogInformation("Retrieved {Count} permissions", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetPermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<Permission?>>> GetPermissionByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetPermissionByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetByExtIdPermissionQuery { ExtId = extId });

            if (result?.Result == null)
            {
                _logger.LogWarning("No permission found for Id: {ExtId}", extId);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved permission for Id: {ExtId}", extId);
            }

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreatePermission")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreatePermission([FromBody] CreatePermissionCommand command)
        {
            _logger.LogInformation("CreatePermission request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Permission created successfully with Id: {PermissionId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdatePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdatePermissionByExtId([FromQuery] Guid extId, [FromBody] UpdatePermissionCommand command)
        {
            _logger.LogInformation("UpdatePermissionByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Permission updated successfully with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeletePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeletePermissionByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeletePermissionByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeletePermissionCommand { ExtId = extId });

            if (result?.Result == true)
                _logger.LogInformation("Permission deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete permission with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
