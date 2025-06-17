using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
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

        [HttpGet("{id}")]
        public async Task<ActionResult<NavigationMenu>> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetNavigationMenuByIdQuery(id));
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create(CreateNavigationMenuCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateNavigationMenuCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            var success = await _mediator.Send(command);
            if (!success)
                return NotFound();

            return Ok("Updated Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _mediator.Send(new DeleteNavigationMenuCommand(id));
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
