using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Application.UserRoles.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/userroles")]
    [Tags("User Roles")]
    public class UserRolesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public UserRolesController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetUserRoleByExtId")]
        public async Task<IActionResult> GetUserRoleByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetUserRoleByIdQuery(extId));
            return Ok(result);
        }

        [HttpPost("CreateUserRole")]
        public async Task<IActionResult> CreateUserRole([FromBody] CreateUserRoleCommand command)
        {
            var userRoleId = await _mediator.Send(command);
            _logger.LogInformation("User Role created successfully with ID: {UserRoleId}",userRoleId.Result);
            return CreatedAtAction(nameof(CreateUserRole),  new { id = userRoleId }, userRoleId);

        }

        [HttpDelete("DeleteUserRoleByExtId")]
        public async Task<IActionResult> DeleteUserRoleByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteUserRoleCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
