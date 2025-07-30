using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NavigationMenusController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;

        public NavigationMenusController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NavigationMenu>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllNavigationMenusQuery());
            return Ok(result);
        }

        [HttpGet("{ExtId}")]
        public async Task<ActionResult<NavigationMenu>> GetById(Guid ExtId)
        {
            var result = await _mediator.Send(new GetNavigationMenuByIdQuery(ExtId));
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create(CreateNavigationMenuCommand command)
        {
            var id = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status201Created, id);
        }

        [HttpPut("{ExtId}")]
        public async Task<ActionResult> Update(Guid ExtId, UpdateNavigationMenuCommand command)
        {
            if (ExtId != command.ExtId)
                return BadRequest("ID mismatch");

            var success = await _mediator.Send(command);
            if (!success)
                return NotFound();

            return Ok("Updated Successfully");
        }

        [HttpDelete("{ExtId}")]
        public async Task<ActionResult> Delete(Guid ExtId)
        {
            var success = await _mediator.Send(new DeleteNavigationMenuCommand(ExtId));
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
