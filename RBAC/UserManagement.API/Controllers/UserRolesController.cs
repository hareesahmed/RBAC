//using MediatR;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using UserManagement.Application.UserRoles.Queries;
//using UserManagement.Application.Roles.Commands;
//using UserManagement.Application.UserRoles.Commands;

//namespace UserManagement.API.Controllers
//{
//    [Route("api/[controller]")]
//    [Tags("User Roles")]
//    [ApiController]
//    public class UserRolesController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly ILogger<UsersController> _logger;
//        public UserRolesController(IMediator mediator, ILogger<UsersController> logger)
//        {
//            _mediator = mediator;
//            _logger = logger;
//        }

//        [HttpGet("{ExtId}")]
//        public async Task<IActionResult> GetUserRoleById(Guid ExtId)
//        {
//            var result = await _mediator.Send(new GetUserRoleByIdQuery(ExtId));

//            if (result == null)
//                return NotFound();

//            return Ok(result);
//        }

//        [HttpPost]
//        public async Task<IActionResult> CreateUserRole([FromBody] CreateUserRoleCommand command)
//        {
//            var userRoleId = await _mediator.Send(command);
//            _logger.LogInformation("User Role created successfully with ID: {UserRoleId}", userRoleId);
//            return CreatedAtAction(nameof(CreateUserRole), new { id = userRoleId }, new { id = userRoleId });
//        }

//        [HttpDelete("{ExtId}")]
//        public async Task<IActionResult> DeleteUserRole(Guid ExtId)
//        {
//            var result = await _mediator.Send(new DeleteUserRoleCommand(ExtId));
//            if (!result)
//                return NotFound("UserRole not found or already deleted.");

//            _logger.LogInformation("UserRole deleted successfully for ID: {UserRoleId}", ExtId);

//            return Ok("UserRole deleted successfully.");
//        }

//    }
//}
