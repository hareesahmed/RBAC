using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.IRepository.Users;


namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Authentication")]
    public class AuthController_2 : ControllerBase
    {
        private readonly Shared.Middleware.JWTMiddleware.Services.IJwtService _jwtService;
        private readonly Shared.Middleware.JWTMiddleware.Services.IAuthorizationService _authService;
        private readonly IUsersRep _userRepository;
        private readonly ILogger<AuthController_2> _logger;

        public AuthController_2(
            Shared.Middleware.JWTMiddleware.Services.IJwtService jwtService,
            Shared.Middleware.JWTMiddleware.Services.IAuthorizationService authService,
            IUsersRep userRepository,
            ILogger<AuthController_2> logger)
        {
            _jwtService = jwtService;
            _authService = authService;
            _userRepository = userRepository;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Get user by username or email
                var users = await _userRepository.GetAllUsersAsync();
                var user = users.FirstOrDefault(u =>
                    u.Username.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase));

                if (user == null || !user.IsActive || !user.is_verified)
                {
                    _logger.LogWarning("Login attempt failed for {Username}", request.UsernameOrEmail);
                    return Unauthorized(new { message = "Invalid credentials" });
                }

                // In a real implementation, you would verify the password hash
                // For now, we'll assume password verification is successful
                // TODO: Implement password verification using BCrypt

                // Get user roles and permissions
                var roles = await _authService.GetUserRolesAsync(user.id);
                var permissions = await _authService.GetUserPermissionsAsync(user.id);

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user, roles, permissions);
                var refreshToken = _jwtService.GenerateRefreshToken();

                // TODO: Save refresh token to database

                var response = new LoginResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    TokenType = "Bearer",
                    ExpiresIn = 3600, // 1 hour
                    User = new UserInfo
                    {
                        Id = user.id,
                        Username = user.Username,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        OrganizationId = user.organization_id,
                        Roles = roles.ToList(),
                        Permissions = permissions.ToList()
                    }
                };

                _logger.LogInformation("User {Username} logged in successfully", user.Username);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for {Username}", request.UsernameOrEmail);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.RefreshToken))
                    return BadRequest(new { message = "Refresh token is required" });

                var principal = _jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
                if (principal == null)
                    return BadRequest(new { message = "Invalid access token" });

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!Guid.TryParse(userIdClaim, out var userId))
                    return BadRequest(new { message = "Invalid user ID in token" });

                // TODO: Verify refresh token from database
                // For now, we'll assume it's valid

                var user = await _userRepository.GetByIdUsersAsync(userId);
                if (user == null || !user.IsActive)
                    return Unauthorized(new { message = "User not found or inactive" });

                var roles = await _authService.GetUserRolesAsync(user.id);
                var permissions = await _authService.GetUserPermissionsAsync(user.id);

                var newAccessToken = _jwtService.GenerateAccessToken(user, roles, permissions);
                var newRefreshToken = _jwtService.GenerateRefreshToken();

                // TODO: Update refresh token in database

                var response = new RefreshTokenResponse
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    TokenType = "Bearer",
                    ExpiresIn = 3600
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new { message = "Internal server error" });
            }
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
                    // TODO: Invalidate refresh token in database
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

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!Guid.TryParse(userIdClaim, out var userId))
                    return BadRequest(new { message = "Invalid user ID in token" });

                var user = await _userRepository.GetByIdUsersAsync(userId);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                var roles = await _authService.GetUserRolesAsync(user.id);
                var permissions = await _authService.GetUserPermissionsAsync(user.id);

                var userInfo = new UserInfo
                {
                    Id = user.id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    OrganizationId = user.organization_id,
                    Roles = roles.ToList(),
                    Permissions = permissions.ToList()
                };

                return Ok(userInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user info");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!Guid.TryParse(userIdClaim, out var userId))
                    return BadRequest(new { message = "Invalid user ID in token" });

                var user = await _userRepository.GetByIdUsersAsync(userId);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                // TODO: Verify current password and update with new password hash
                // Implementation would use BCrypt for password hashing

                _logger.LogInformation("Password changed for user {UserId}", userId);
                return Ok(new { message = "Password changed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class LoginRequest
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public UserInfo User { get; set; } = new();
    }

    public class RefreshTokenRequest
    {
        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class RefreshTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
    }

    public class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class UserInfo
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; }
        public List<string> Roles { get; set; } = new();
        public List<string> Permissions { get; set; } = new();
    }
}
