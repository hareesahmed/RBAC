using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/menu-items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<UsersController> _logger;
        public MenuItemsController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _mediator.Send(new GetAllMenuItemsQuery()));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
            => Ok(await _mediator.Send(new GetMenuItemByIdQuery { Id = id }));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MenuItem item)
        {
            var id = await _mediator.Send(new CreateMenuItemCommand { MenuItem = item });

            return Ok(new
            {
                message = "Menu item created successfully.",
                id = id
            });
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] MenuItem item)
        {
            var result = await _mediator.Send(new UpdateMenuItemCommand { MenuItem = item });

            if (result)
                return Ok(new { message = "Menu item updated successfully." });

            return NotFound(new { message = "Menu item not found or update failed." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteMenuItemCommand { Id = id });

            if (result)
                return Ok(new { message = "Menu item deleted successfully." });

            return NotFound(new { message = "Menu item not found or delete failed." });
        }
    }
}
