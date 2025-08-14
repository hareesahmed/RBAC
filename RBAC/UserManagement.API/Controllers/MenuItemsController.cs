using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/menuitems")]
    [Tags("Menu Items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllMenuItems")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<MenuItem>>>> GetAllMenuItems()
        {
            var result = await _mediator.Send(new GetAllMenuItemsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<MenuItem>>> GetMenuItemByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetMenuItemByextIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateMenuItem")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateMenuItem([FromBody] CreateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateMenuItemByExtId([FromQuery] Guid extId, [FromBody] UpdateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteMenuItemByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteMenuItemCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
