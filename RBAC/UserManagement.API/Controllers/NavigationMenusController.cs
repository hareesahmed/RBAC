using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/navigationmenu")]
    [ApiVersion("1.0")]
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
        public async Task<ActionResult<ResponseEntity<IEnumerable<NavigationMenu>>>> GetAllNavigationMenus()
        {
            var result = await _mediator.Send(new GetAllNavigationMenusQuery());
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<NavigationMenu>>> GetNavigationMenuByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new GetNavigationMenuByExtIdQuery(extId));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateNavigationMenu")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateNavigationMenu([FromBody] CreateNavigationMenuCommand command)
        {
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateNavigationMenuByExtId([FromQuery] Guid extId, [FromBody] UpdateNavigationMenuCommand command)
        {
            command.ExtId = extId;
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteNavigationMenuByExtId([FromQuery] Guid extId)
        {
            var result = await _mediator.Send(new DeleteNavigationMenuCommand(extId));
            return StatusCode(result.StatusCode, result);
        }
    }
}
