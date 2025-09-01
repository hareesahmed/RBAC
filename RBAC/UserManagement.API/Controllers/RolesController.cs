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
            _logger.LogInformation("Request received to get all roles");

            var result = await _mediator.Send(new GetAllRoleQuery());

            _logger.LogInformation("Retrieved {Count} roles", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetRoleByExtId")]
        public async Task<IActionResult> GetRoleByExtId(Guid extId)
        {
            _logger.LogInformation("Request received to get role by ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new GetRoleByExtIdQuery { ExtId = extId });

            if (result.Result == null)
                _logger.LogWarning("No role found for ExtId: {ExtId}", extId);
            else
                _logger.LogInformation("Role retrieved successfully for ExtId: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetRolesByUserName")]
        public async Task<IActionResult> GetUserRolesByUserName(string userName)
        {
            _logger.LogInformation("Request received to get roles for UserName: {UserName}", userName);

            var roleList = await _mediator.Send(new GetRoleByUserNameQuery(userName));

            _logger.LogInformation("Retrieved {Count} roles for UserName: {UserName}", roleList?.Result ?.Count() ?? 0, userName);

            return Ok(roleList);
        }

        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command)
        {
            _logger.LogInformation("Request received to create role: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Role created successfully with ExtId: {ExtId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateRoleByExtId")]
        public async Task<IActionResult> UpdateRoleByExtId([FromBody] UpdateRoleCommand command)
        {
            _logger.LogInformation("Request received to update role with ExtId: {ExtId} and data: {@Command}", command.ExtId, command);

            var result = await _mediator.Send(command);

            if (result.Result)
                _logger.LogInformation("Role updated successfully with ExtId: {ExtId}", command.ExtId);
            else
                _logger.LogWarning("Failed to update role with ExtId: {ExtId}", command.ExtId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteRoleByExtId")]
        public async Task<IActionResult> DeleteRoleByExtId(Guid extId)
        {
            _logger.LogInformation("Request received to delete role with ExtId: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteRoleCommand { ExtId = extId });

            if (result.Result)
                _logger.LogInformation("Role deleted successfully with ExtId: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete role with ExtId: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
