using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/menuitems")]
    [ApiVersion("1.0")]
    [Tags("Menu Items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MenuItemsController> _logger;

        public MenuItemsController(IMediator mediator, ILogger<MenuItemsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("GetAllMenuItems")]
        public async Task<ActionResult<ResponseEntity<IEnumerable<MenuItem>>>> GetAllMenuItems()
        {
            _logger.LogInformation("GetAllMenuItems request received");

            var result = await _mediator.Send(new GetAllMenuItemsQuery());

            _logger.LogInformation("Retrieved {Count} menu items", result?.Result?.Count() ?? 0);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<MenuItem>>> GetMenuItemByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("GetMenuItemByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new GetMenuItemByExtIdQuery(extId));

            if (result?.Result == null)
                _logger.LogWarning("No menu item found for Id: {ExtId}", extId);
            else
                _logger.LogInformation("Menu item retrieved successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("CreateMenuItem")]
        public async Task<ActionResult<ResponseEntity<Guid>>> CreateMenuItem([FromBody] CreateMenuItemCommand command)
        {
            _logger.LogInformation("CreateMenuItem request received: {@Command}", command);

            var result = await _mediator.Send(command);

            _logger.LogInformation("Menu item created successfully with Id: {MenuItemId}", result?.Result);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> UpdateMenuItemByExtId([FromQuery] Guid extId, [FromBody] UpdateMenuItemCommand command)
        {
            _logger.LogInformation("UpdateMenuItemByExtId request received for Id: {ExtId} with data: {@Command}", extId, command);

            command.ExtId = extId;
            var result = await _mediator.Send(command);

            _logger.LogInformation("Menu item updated successfully for Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMenuItemByExtId")]
        public async Task<ActionResult<ResponseEntity<bool>>> DeleteMenuItemByExtId([FromQuery] Guid extId)
        {
            _logger.LogInformation("DeleteMenuItemByExtId request received for Id: {ExtId}", extId);

            var result = await _mediator.Send(new DeleteMenuItemCommand { ExtId = extId });

            if (result?.Result == true)
                _logger.LogInformation("Menu item deleted successfully with Id: {ExtId}", extId);
            else
                _logger.LogWarning("Failed to delete menu item with Id: {ExtId}", extId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
