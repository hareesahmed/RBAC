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
            var response = await _mediator.Send(new GetAllUsersQuery());
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetUserByExtId")]
        public async Task<IActionResult> GetUserByExtId(Guid extId)
        {
            var response = await _mediator.Send(new GetUsersByExtIdQuery { ExtId = extId });
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("CreateUsers")]
        public async Task<IActionResult> CreateUsers([FromBody] CreateUsersCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateUserByExtId")]
        public async Task<IActionResult> UpdateUserByExtId(Guid extId, [FromBody] UpdateUsersCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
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
            return Ok(response);
        }
    }
}
