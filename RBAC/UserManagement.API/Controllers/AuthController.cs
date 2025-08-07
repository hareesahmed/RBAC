using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Requests;
using UserManagement.Domain.Models.Responses;


namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Authentication")]
    public class AuthController : ControllerBase
    {
        private readonly AuthenticationMiddleware.Services.IAuthorizationService _authService;
        private readonly IUsersRepository _userRepository;
        private readonly ILogger<AuthController> _logger;
        private readonly IMediator _mediator;

        public AuthController(
            AuthenticationMiddleware.Services.IAuthorizationService authService,
            IUsersRepository userRepository,
            ILogger<AuthController> logger, IMediator mediator)
        {
            _authService = authService;
            _userRepository = userRepository;
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserCommand command)
        {
            try
            {
                var userId = await _mediator.Send(command);
                return Ok(new
                {
                    message = "You are registered successfully. Please verify your email to activate your account."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred.", details = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] string token)
        {
            var command = new VerifyEmailCommand { Token = token };
            await _mediator.Send(command);
            return Ok("Email verified successfully!");
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command)
        {
            var response = await _mediator.Send(command);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (Guid.TryParse(userIdClaim, out var userId))
                {
                    _logger.LogInformation("User {UserId} logged out", userId);
                }

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        //[HttpGet("me")]
        //[Authorize]
        //public async Task<IActionResult> GetCurrentUser()
        //{
        //    try
        //    {
        //        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //        if (!Guid.TryParse(userIdClaim, out var userId))
        //            return BadRequest(new { message = "Invalid user ID in token" });

        //        var user = await _userRepository.GetByIdUsersAsync(userId);
        //        if (user == null)
        //            return NotFound(new { message = "User not found" });

        //        var roles = await _authService.GetUserRolesAsync(user.ExtId);
        //        var permissions = await _authService.GetUserPermissionsAsync(user.ExtId);

        //        var userInfo = new UserInfoResponse
        //        {
        //          //  Ext_Id = user.ExtId,
        //            Username = user.Username,
        //            Email = user.Email,
        //            FirstName = user.FirstName,
        //            LastName = user.LastName,
        //            OrganizationId = user.OrganizationId,
        //            Roles = roles.ToList(),
        //            Permissions = permissions.ToList()
        //        };

        //        return Ok(userInfo);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error getting current user info");
        //        return StatusCode(500, new { message = "Internal server error" });
        //    }
        //}

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? User.FindFirstValue(ClaimTypes.Name)
                           ?? User.FindFirstValue("sub");

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return Unauthorized(new { message = "Invalid user identity" });

            var command = new ChangePasswordCommand
            {
                UserId = userId,
                OldPassword = request.CurrentPassword,
                NewPassword = request.NewPassword
            };

            await _mediator.Send(command);
            _logger.LogInformation("Password changed for user {UserId}", userId);
            return Ok("Password changed successfully");
        }
    }

}
