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
    [Route("api/v1/menu-items")]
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
        [HttpGet("{ExtId}")]
        public async Task<ActionResult<ResponseEntity<MenuItem>>> GetById(Guid ExtId)
        {
            var result = await _mediator.Send(new GetMenuItemByIdQuery(ExtId));
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateMenuItemCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("{ExtId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Update(Guid ExtId, [FromBody] UpdateMenuItemCommand command)
        {
            if (ExtId != command.ExtId)
                return BadRequest(new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 400,
                    Success = false,
                    Message = "ext_id in route does not match request body."
                });

            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("{ExtId}")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete(Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteMenuItemCommand { ExtId = ExtId });
            return StatusCode(result.StatusCode, result);
        }
    }
}
