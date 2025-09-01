using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Users.Commands;
using UserManagement.Application.Users.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/users")]
    [ApiVersion("1.0")]
    [Tags("Users")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            _logger.LogInformation("Get all users request received");

            var response = await _mediator.Send(new GetAllUsersQuery());

            _logger.LogInformation("Retrieved {Count} users", response?.Result?.Count() ?? 0);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetUserByExtId")]
        public async Task<IActionResult> GetUserByExtId(Guid extId)
        {
            _logger.LogInformation("Get user by ID request received: {UserId}", extId);

            var response = await _mediator.Send(new GetUsersByExtIdQuery { ExtId = extId });

            _logger.LogInformation("User retrieved successfully: {UserId}", extId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateUsers")]
        public async Task<IActionResult> CreateUsers([FromBody] CreateUsersCommand command)
        {
            _logger.LogInformation("Create user request received: {@Command}", command);
            var result = await _mediator.Send(command);
            _logger.LogInformation("User created successfully with ID: {UserId}", result);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateUserByExtId")]
        public async Task<IActionResult> UpdateUserByExtId(Guid extId, [FromBody] UpdateUsersCommand command)
        {
            _logger.LogInformation("Update user request received for ID: {UserId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("User updated successfully with ID: {UserId}", extId);

            return Ok(result);
        }

        [HttpDelete("DeleteUserByExtId")]
        public async Task<IActionResult> DeleteUserByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteUserCommand { ExtId = extId });
            return Ok(result);
        }

        [HttpGet("GetLoginDetailsByUserId")]
        public async Task<IActionResult> GetLoginDetails(Guid userId)
        {
            var query = new GetLoginDetailsQuery(userId);
            var response = await _mediator.Send(query);

            if (!response.Success)
                return StatusCode(response.StatusCode, response);

            return Ok(response);
        }
    }
}
