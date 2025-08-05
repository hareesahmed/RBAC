using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v1/system/navigationmenu")]
    [Tags("Navigation Menu")]
    public class NavigationMenusController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<NavigationMenusController> _logger;

        public NavigationMenusController(IMediator mediator, ILogger<NavigationMenusController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllNavigationMenus")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<NavigationMenu>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllNavigationMenusQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<NavigationMenu>>> GetById([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new GetNavigationMenuByIdQuery(ExtId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateNavigationMenu")]
        public async Task<ActionResult<ResponseEntity<Guid>>> Create([FromBody] CreateNavigationMenuCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> Update([FromQuery] Guid ExtId, [FromBody] UpdateNavigationMenuCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> Delete([FromQuery] Guid ExtId)
        {
            var result = await _mediator.Send(new DeleteNavigationMenuCommand(ExtId));
            return StatusCode(result.StatusCode, result);
        }
    }
}
