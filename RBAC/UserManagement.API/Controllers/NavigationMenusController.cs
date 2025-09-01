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
            _logger.LogInformation("GetAllNavigationMenus request received");

            var result = await _mediator.Send(new GetAllNavigationMenusQuery());

            _logger.LogInformation("Retrieved {Count} navigation menus", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<NavigationMenu>>> GetNavigationMenuByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetNavigationMenuByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetNavigationMenuByExtIdQuery(extId));

            if (result?.Result == null)
                _logger.LogWarning("No navigation menu found for Id: {ExtId}", extId);
            else
                _logger.LogInformation("Navigation menu retrieved successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateNavigationMenu")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateNavigationMenu([FromBody] CreateNavigationMenuCommand command)
        {
            _logger.LogInformation("CreateNavigationMenu request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Navigation menu created successfully with Id: {NavigationMenuId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateNavigationMenuByExtId([FromQuery] Guid extId, [FromBody] UpdateNavigationMenuCommand command)
        {
            _logger.LogInformation("UpdateNavigationMenuByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Navigation menu updated successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteNavigationMenuByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteNavigationMenuByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeleteNavigationMenuByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteNavigationMenuCommand(extId));

            if (result?.Result == true)
                _logger.LogInformation("Navigation menu deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete navigation menu with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
