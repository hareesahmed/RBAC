using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/rolepermission")]
    [Tags("Role Permission")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public RolePermissionsController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetRolePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<RolePermission?>>> GetRolePermissionByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetRolePermissionsByExtIdQuery { ExtId = extId });
            return Ok(result);
        }

        [HttpPost("CreateRolePermissions")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateRolePermissions([FromBody] CreateRolePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

    }
}
