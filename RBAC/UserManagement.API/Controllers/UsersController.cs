using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagement.Application.Users.Commands;
using UserManagement.Application.Users.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUsersCommand command)
        {
            _logger.LogInformation("Create user request received: {@Command}", command);
            var id = await _mediator.Send(command);
            _logger.LogInformation("User created successfully with ID: {UserId}", id);

            return Ok(new
            {
                message = "Customer created successfully.",
                id = id
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUsersCommand command)
        {
            _logger.LogInformation("Update user request received for ID: {UserId} with data: {@Command}", id, command);

            command.Id = id;
            await _mediator.Send(command);

            _logger.LogInformation("User updated successfully with ID: {UserId}", id);

            return Ok(new
            {
                message = "Customer updated successfully.",
                id = id
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogWarning("Delete user request received for ID: {UserId}", id);

            await _mediator.Send(new DeleteUserCommand { Id = id });

            _logger.LogInformation("User deleted successfully with ID: {UserId}", id);

            return Ok(new
            {
                message = "Customer deleted successfully.",
                id = id
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            _logger.LogInformation("Get user by ID request received: {UserId}", id);

            var user = await _mediator.Send(new GetUsersByIdQuery { Id = id });

            if (user == null)
            {
                _logger.LogWarning("User not found for ID: {UserId}", id);
                return NotFound(new { message = "Customer not found." });
            }

            _logger.LogInformation("User retrieved successfully: {UserId}", id);
            return Ok(user);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Get all users request received");

            var users = await _mediator.Send(new GetAllUsersQuery());

            _logger.LogInformation("Retrieved {Count} users", users?.Count() ?? 0);
            return Ok(users);
        }
    }
}
