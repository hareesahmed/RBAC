using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Tags("Role")]
    [Route("api/v1/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public RoleController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRole()
        {
            var roleList = await _mediator.Send(new GetAllRoleQuery());
            return Ok(roleList);
        }

        [HttpGet("GetRoleByExtId")]
        public async Task<IActionResult> GetRoleByExtId(Guid ExtId)
        {
            var result = await _mediator.Send(new GetRoleByIdQuery(ExtId));

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
        {
            var roleId = await _mediator.Send(command);
            return CreatedAtAction(nameof(CreateRole), new { id = roleId }, new { id = roleId });
        }

        [HttpPut("UpdateRoleByExtId")]
        public async Task<IActionResult> UpdateRoleByExtId([FromBody] UpdateRoleCommand command)
        {
            var updatedId = await _mediator.Send(command);
            return Ok(new { Message = "Role updated successfully", Id = updatedId });
        }

        [HttpDelete("DeleteRoleByExtId")]
        public async Task<IActionResult> DeleteRoleByExtId(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteRoleCommand(ExtId));
            if (!result)
                return NotFound("Role not found or already deleted.");

            return Ok("Role deleted successfully.");
        }


    }
}
