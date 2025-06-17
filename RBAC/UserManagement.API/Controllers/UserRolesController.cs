using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.UserRoles.Commands;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [Tags("User Roles")]
    [ApiController]
    public class UserRolesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public UserRolesController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserRoleById(Guid id)
        {
            var result = await _mediator.Send(new GetUserRoleByIdQuery(id));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserRole([FromBody] CreateUserRoleCommand command)
        {
            var userRoleId = await _mediator.Send(command);
            _logger.LogInformation("User Role created successfully with ID: {UserRoleId}", userRoleId);
            return CreatedAtAction(nameof(CreateUserRole), new { id = userRoleId }, new { id = userRoleId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserRole(Guid id)
        {
            var result = await _mediator.Send(new DeleteUserRoleCommand(id));
            if (!result)
                return NotFound("UserRole not found or already deleted.");

            _logger.LogInformation("UserRole deleted successfully for ID: {UserRoleId}", id);

            return Ok("UserRole deleted successfully.");
        }

    }
}
