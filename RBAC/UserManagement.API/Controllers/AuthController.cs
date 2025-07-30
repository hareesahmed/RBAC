//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using UserManagement.Application.Auth.Commands;
//using UserManagement.Domain.Models.Requests;
//using System.Security.Claims;

//namespace UserManagement.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly IMediator _mediator;
//        private readonly ILogger<UsersController> _logger;

//        public AuthController(IMediator mediator, ILogger<UsersController> logger)
//        {
//            _mediator = mediator;
//            _logger = logger;
//        }

//        [HttpPost("register")]
//        public async Task<IActionResult> Register(RegisterUserCommand command)
//        {
//            try
//            {
//                var userId = await _mediator.Send(command);
//                return Ok(new
//                {
//                    message = "You are registered successfully. Please verify your email to activate your account."
//                });
//            }
//            catch (ArgumentException ex)
//            {
//                return BadRequest(new { message = ex.Message });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
//            }
//        }

//        [HttpPost("change-password")]
//        [Authorize]
//        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
//        {
//            var userName = User.FindFirstValue(ClaimTypes.NameIdentifier)
//                         ?? User.FindFirstValue(ClaimTypes.Name)
//                         ?? User.FindFirstValue("sub");

//            if (string.IsNullOrEmpty(userName))
//                return Unauthorized();

//            var command = new ChangePasswordCommand
//            {
//                UserName = userName,
//                OldPassword = request.OldPassword,
//                NewPassword = request.NewPassword
//            };

//            await _mediator.Send(command);
//            return Ok("Password changed successfully");
//        }
//        [HttpGet("verify-email")]
//        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
//        {
//            var command = new VerifyEmailCommand { Token = token };
//            await _mediator.Send(command);
//            return Ok("Email verified successfully!");
//        }
//        [HttpPost("Login")]
//        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
//        {
//            var response = await _mediator.Send(command);
//            return Ok(response);

//        }

//        [HttpPost("refresh")]
//        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
//        {
//            var result = await _mediator.Send(command);
//            return Ok(result);
//        }
//        [Authorize]
//        [HttpPost("logout")]
//        public async Task<IActionResult> Logout([FromBody] LogoutUserCommand command)
//        {
//            var response = await _mediator.Send(command);
//            return StatusCode(response.StatusCode, response);
//        }

//    }
//}
