using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Application.Users.Commands;
using UserManagement.Application.Users.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("CreateUsers")]
        public async Task<IActionResult> Create([FromBody] CreateUsersCommand command)
        {
            _logger.LogInformation("Create user request received: {@Command}", command);
            var result = await _mediator.Send(command);
            _logger.LogInformation("User created successfully with ID: {UserId}", result);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateUserByExtId")]
        public async Task<IActionResult> UpdateUserByExtId(Guid ExtId, [FromBody] UpdateUsersCommand command)
        {
            _logger.LogInformation("Update user request received for ID: {UserId} with data: {@Command}", ExtId, command);

            command.ExtId = ExtId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("User updated successfully with ID: {UserId}", ExtId);

            return Ok(result);
        }

        [HttpDelete("DeleteUserByExtId")]
        public async Task<IActionResult> DeleteUserByExtId(Guid extId)
        {
            var result = await _mediator.Send(new DeleteUserCommand { ExtId = extId });
            return Ok(result);
        }

        [HttpGet("GetUserByExtId")]
        public async Task<IActionResult> GetUserByExtId(Guid ExtId)
        {
            _logger.LogInformation("Get user by ID request received: {UserId}", ExtId);

            var response = await _mediator.Send(new GetUsersByIdQuery { ExtId = ExtId });

            _logger.LogInformation("User retrieved successfully: {UserId}", ExtId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetUsers")]
        public async Task<IActionResult> GetUsers()
        {
            _logger.LogInformation("Get all users request received");

            var response = await _mediator.Send(new GetAllUsersQuery());

            _logger.LogInformation("Retrieved {Count} users", response?.Result?.Count() ?? 0);

            return StatusCode(response.StatusCode, response);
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
