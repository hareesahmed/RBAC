using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.Models.Requests;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/auth")]
    [ApiVersion("1.0")]
    [Tags("Authentication")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IMediator mediator, ILogger<AuthController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterUserCommand command)
        {
            _logger.LogInformation("Register request received: {@Command}", command);

            var response = await _mediator.Send(command);

            _logger.LogInformation("User registration completed with status: {StatusCode}", response.StatusCode);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("VerifyEmail")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            _logger.LogInformation("VerifyEmail request received with token: {Token}", token);

            var command = new VerifyEmailCommand { Token = token };
            await _mediator.Send(command);

            _logger.LogInformation("Email verified successfully for token: {Token}", token);

            return Ok("Email verified successfully!");
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            _logger.LogInformation("Login attempt for user: {UsernameOrEmail}", command.UsernameOrEmail);

            var response = await _mediator.Send(command);

            if (response.StatusCode == StatusCodes.Status200OK)
            {
                _logger.LogInformation("Login successful for user: {UsernameOrEmail}", command.UsernameOrEmail);
                return Ok(response);
            }

            _logger.LogWarning("Login failed for user: {UsernameOrEmail}, Status: {StatusCode}", command.UsernameOrEmail, response.StatusCode);

            return StatusCode(response.StatusCode, response);
        }


        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            _logger.LogInformation("RefreshToken request received");

            var response = await _mediator.Send(command);

            _logger.LogInformation("RefreshToken processed with status: {StatusCode}", response.StatusCode);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetCurrentUser")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation("GetCurrentUser request received for UserId: {UserId}", userIdClaim);

            var query = new GetLoginDetailsQuery(Guid.Parse(userIdClaim));
            var response = await _mediator.Send(query);

            _logger.LogInformation("User details retrieved for UserId: {UserId}", userIdClaim);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("ChangePassword")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest command)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            _logger.LogInformation("ChangePassword request received for UserId: {UserId}", userIdClaim);

            var response = await _mediator.Send(new ChangePasswordCommand
            {
                OldPassword = command.CurrentPassword,
                NewPassword = command.NewPassword
            });

            if (response.StatusCode == StatusCodes.Status200OK)
                _logger.LogInformation("Password changed successfully for UserId: {UserId}", userIdClaim);
            else
                _logger.LogWarning("Password change failed for UserId: {UserId}, Status: {StatusCode}", userIdClaim, response.StatusCode);

            return StatusCode(response.StatusCode, response);
        }
    }
}
