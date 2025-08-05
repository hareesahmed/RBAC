using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/menuitems")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllMenuItems")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<MenuItem>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllMenuItemsQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<MenuItem>>> GetById([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetMenuItemByIdQuery(ExtId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateMenuItem")]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromQuery] Guid ExtId, [FromBody] UpdateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteMenuItemCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
