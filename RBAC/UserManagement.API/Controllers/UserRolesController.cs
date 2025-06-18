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

        public UserRolesController(IMediator mediator)
        {
            _mediator = mediator;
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
            return CreatedAtAction(nameof(CreateUserRole), new { id = userRoleId }, new { id = userRoleId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserRole(Guid id)
        {
            var result = await _mediator.Send(new DeleteUserRoleCommand(id));
            if (!result)
                return NotFound("UserRole not found or already deleted.");

            return Ok("UserRole deleted successfully.");
        }

    }
}
