using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Users.Commands;
using UserManagement.Application.Users.Queries;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUsersCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new
            {
                message = "Customer created successfully.",
                id = id
            });
            //return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUsersCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return Ok(new
            {
                message = "Customer updated successfully.",
                id = id
            });
            //return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteUserCommand { Id = id });
            return Ok(new
            {
                message = "Customer deleted successfully.",
                id = id
            });
            //return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _mediator.Send(new GetUsersByIdQuery { Id = id });
            return user != null ? Ok(user) : NotFound(new { message = "Customer not found." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _mediator.Send(new GetAllUsersQuery());
            return Ok(users);
        }

        [HttpGet("{userId}/login-details")]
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
