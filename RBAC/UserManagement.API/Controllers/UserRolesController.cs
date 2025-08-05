using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Application.UserRoles.Queries;
using UserManagement.Domain.Models.Common;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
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

        [HttpGet("{ExtId}")]
        public async Task<IActionResult> GetUserRoleById(Guid ExtId)
        {
            var result = await _mediator.Send(new GetUserRoleByIdQuery(ExtId));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("CreateUserRoles")]
        public async Task<IActionResult> CreateUserRole([FromBody] CreateUserRoleCommand command)
        {
            var userRoleId = await _mediator.Send(command);
            _logger.LogInformation("User Role created successfully with ID: {UserRoleId}",userRoleId.Result);
            return CreatedAtAction(nameof(CreateUserRole),  new { id = userRoleId }, userRoleId);

        }

        [HttpDelete("{ExtId}")]
        public async Task<IActionResult> DeleteUserRole(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteUserRoleCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
           
        }
       

    }
}
