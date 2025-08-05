using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public RolePermissionsController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // POST: api/RolePermissions
        [HttpPost("CreateRolePermissions")]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateRolePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode,result);
        }

        // GET: api/RolePermissions/GetRolePermissionByExtId
        [HttpGet("GetRolePermissionByExtId")]
        public async Task<ActionResult<ResponseEntity<RolePermission?>>> GetRolePermissionByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetRolePermissionsByExtIdQuery { ExtId = extId });
            return Ok(result);
        }

        // Optional: DELETE - if needed
        // [HttpDelete("{ExtId}")]
        // public async Task<IActionResult> Delete(Guid ExtId)
        // {
        //     await _mediator.Send(new DeleteRolePermissionCommand(ExtId));
        //     return NoContent();
        // }
    }
}
