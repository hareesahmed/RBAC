using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.Roles.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/role")]
    [Tags("Role")]
    [ApiVersion("1.0")]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RoleController> _logger;

        public RoleController(IMediator mediator, ILogger<RoleController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllRole")]
        public async Task<IActionResult> GetAllRole()
        {
            var result = await _mediator.Send(new GetAllRoleQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetRoleByExtId")]
        public async Task<IActionResult> GetRoleByExtId(Guid extId)
        {
            var result = await _mediator.Send(new GetRoleByExtIdQuery { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetRolesByUserName")]
        public async Task<IActionResult> GetUserRolesByUserName(string userName)
        {
            var roleList = await _mediator.Send(new GetRoleByUserNameQuery(userName));
            return Ok(roleList);
        }

        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateRoleByExtId")]
        public async Task<IActionResult> UpdateRoleByExtId([FromBody] UpdateRoleCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteRoleByExtId")]
        public async Task<IActionResult> DeleteRoleByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteRoleCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
