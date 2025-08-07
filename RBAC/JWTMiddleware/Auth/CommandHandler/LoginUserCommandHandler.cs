//using AuthenticationMiddleware.Services;
//using JWTMiddleware.Auth.Command;
//using MediatR;
//using Microsoft.Extensions.Logging;
//using UserManagement.Domain.IRepository.Users;
//using UserManagement.Domain.Models.Common;
//using UserManagement.Domain.Models.Responses;


//namespace JWTMiddleware.Auth.CommandHandler
//{
//    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, ResponseEntity<LoginResponse>>
//    {
//        private readonly IUsersRepository _userRepository;
//        private readonly IAuthorizationService _authRepository;
//        private readonly IJwtService _jwtService;
//        private readonly ILogger<LoginUserCommandHandler> _logger;

//        public LoginUserCommandHandler(
//            IUsersRepository userRepository,
//            IAuthorizationService authService,
//            IJwtService jwtService,
//            ILogger<LoginUserCommandHandler> logger)
//        {
//            _userRepository = userRepository;
//            _authRepository = authService;
//            _jwtService = jwtService;
//            _logger = logger;
//        }

//        public async Task<ResponseEntity<LoginResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var users = await _userRepository.GetAllUsersAsync();
//                var user = users.FirstOrDefault(u =>
//                    u.Username.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
//                    u.Email.Equals(request.UsernameOrEmail, StringComparison.OrdinalIgnoreCase));

//                if (user == null)
//                {
//                    return new ResponseEntity<LoginResponse>
//                    {
//                        StatusCode = 401,
//                        Success = false,
//                        Message = "Invalid username or password"
//                    };
//                }

//                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
//                {
//                    int newAttempts = user.FailedLoginAttempts + 1;
//                    DateTime? lockUntil = newAttempts >= 5 ? DateTime.UtcNow.AddMinutes(5) : null;

//                    await _authRepository.UpdateFailedLoginAsync(user.ExtId, newAttempts, lockUntil);

//                    return new ResponseEntity<LoginResponse>
//                    {
//                        StatusCode = 401,
//                        Success = false,
//                        Message = "Invalid username or password"
//                    };
//                }

//                if (!user.IsVerified|| !user.IsActive)
//                {
//                    return new ResponseEntity<LoginResponse>
//                    {
//                        StatusCode = 401,
//                        Success = false,
//                        Message = "Email not verified or account inactive"
//                    };
//                }

//                var validatedUser = await _authRepository.ValidateUserAsync(user.Username, user.PasswordHash, request.SelectedRole);
//                if (validatedUser == null)
//                {
//                    return new ResponseEntity<LoginResponse>
//                    {
//                        StatusCode = 401,
//                        Success = false,
//                        Message = "Invalid role or credentials"
//                    };
//                }

//                await _authRepository.ResetFailedLoginAsync(user.ExtId);

//                var roles = await _authRepository.GetUserRolesAsync(user.ExtId);
//                var permissions = await _authRepository.GetUserPermissionsAsync(user.ExtId);

//                var accessToken = _jwtService.GenerateAccessToken(user, roles, permissions);
//                var refreshToken = _jwtService.GenerateRefreshToken();

//                Guid sessionId = await _authRepository.CreateUserSessionAsync(user.ExtId, accessToken, refreshToken);
//                await _authRepository.RbacAuditlog(user.OrganizationId, user.ExtId, "NewSession", sessionId);

//                var response = new LoginResponse
//                {
//                    AccessToken = accessToken,
//                    RefreshToken = refreshToken,
//                    TokenType = "Bearer",
//                    ExpiresIn = 3600,
//                    User = new UserInfoResponse
//                    {
//                        ExtId = user.ExtId,
//                        Username = user.Username,
//                        Email = user.Email,
//                        FirstName = user.FirstName,
//                        LastName = user.LastName,
//                        OrganizationId = user.OrganizationId,
//                        Roles = roles.ToList(),
//                        Permissions = permissions.ToList()
//                    }
//                };

//                return new ResponseEntity<LoginResponse>
//                {
//                    StatusCode = 200,
//                    Success = true,
//                    Message = "Login successful",
//                    Result = response
//                };
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Login failed for {Username}", request.UsernameOrEmail);
//                return new ResponseEntity<LoginResponse>
//                {
//                    StatusCode = 500,
//                    Success = false,
//                    Message = "Internal server error"
//                };
//            }
//        }
//    }
//}
