using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Application.RolesPermissions.Queries;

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
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRolePermissionCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetByRoleId), new { roleId = command.RoleId }, new { id = result });
        }

        // GET: api/RolePermissions/role/{roleId}
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetByRoleId(int roleId)
        {
            var result = await _mediator.Send(new GetRolePermissionsByRoleIdQuery(roleId));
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
