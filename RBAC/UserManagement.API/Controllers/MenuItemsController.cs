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
    [Route("api/menu-items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MenuItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<ActionResult<ResponseEntity<IEnumerable<MenuItem>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllMenuItemsQuery());
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("{extId}")]
        public async Task<ActionResult<ResponseEntity<MenuItem>>> GetById(Guid extId)
        {
            var result = await _mediator.Send(new GetMenuItemByExtIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Update(Guid extId, [FromBody] UpdateMenuItemCommand command)
        {
            if (extId != command.ExtId)
                return BadRequest(new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 400,
                    Success = false,
                    Message = "ExtId in route does not match request body."
                });

            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("{extId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid extId)
        {
            var result = await _mediator.Send(new DeleteMenuItemCommand { ExtId = extId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
