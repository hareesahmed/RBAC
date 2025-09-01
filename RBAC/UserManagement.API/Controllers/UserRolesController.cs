using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Application.UserRoles.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/userroles")]
    [ApiVersion("1.0")]
    [Tags("User Roles")]
    public class UserRolesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UserRolesController> _logger;
        public UserRolesController(IMediator mediator, ILogger<UserRolesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetUserRoleByExtId")]
        public async Task<IActionResult> GetUserRoleByExtId(Guid extId)
        {
            _logger.LogInformation("Fetching User Role with ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new GetUserRoleByExtIdQuery(extId));

            if (result == null)
            {
                _logger.LogWarning("User Role with ExtId: {ExtId} not found", extId);
                return NotFound();
            }

            _logger.LogInformation("User Role with ExtId: {ExtId} retrieved successfully", extId);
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
            _logger.LogInformation("Attempting to delete User Role with ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteUserRoleCommand { ExtId = extId });

            if (result.StatusCode == 200)
                _logger.LogInformation("User Role with ExtId: {ExtId} deleted successfully", extId);
            else
                _logger.LogWarning("Failed to delete User Role with ExtId: {ExtId}, Status: {StatusCode}", extId, result.StatusCode);

            return StatusCode(result.StatusCode, result);
        }
    }
}
