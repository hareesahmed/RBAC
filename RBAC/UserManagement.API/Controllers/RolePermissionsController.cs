using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/rolepermission")]
    [ApiVersion("1.0")]
    [Tags("Role Permission")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RolePermissionsController> _logger;

        public RolePermissionsController(IMediator mediator, ILogger<RolePermissionsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetRolePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<RolePermission?>>> GetRolePermissionByExtId(Guid extId)
        {
            _logger.LogInformation("GetRolePermissionByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetRolePermissionsByExtIdQuery { ExtId = extId });

            if (result == null)
            {
                _logger.LogWarning("No role permission found for Id: {ExtId}", extId);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved role permission for Id: {ExtId}", extId);
            }

            return StatusCode(result?.StatusCode ?? 200, result);
        }

        [HttpPost("CreateRolePermissions")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateRolePermissions([FromBody] CreateRolePermissionCommand command)
        {
            _logger.LogInformation("CreateRolePermissions request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("RolePermission created successfully with Id: {RolePermissionId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }
    }
}
