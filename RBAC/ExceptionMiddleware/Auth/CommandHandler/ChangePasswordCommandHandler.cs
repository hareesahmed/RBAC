using AuthenticationMiddleware.Services;
using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using UserManagement.Domain.Models.Common;

namespace JWTMiddleware.Auth.CommandHandler
{
    public class ChangePasswordCommandHandler
        : IRequestHandler<ChangePasswordCommand, ResponseEntity<bool>>
    {
        private readonly IAuthorizationService _authorizationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangePasswordCommandHandler(
            IAuthorizationService authorizationService,
            IHttpContextAccessor httpContextAccessor)
        {
            _authorizationService = authorizationService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ResponseEntity<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var httpUser = _httpContextAccessor.HttpContext?.User;
                var userIdStr = httpUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                             ?? httpUser?.FindFirst(ClaimTypes.Name)?.Value
                             ?? httpUser?.FindFirst("sub")?.Value;

                var isValidGuid = Guid.TryParse(userIdStr, out var userId);
                var user = isValidGuid ? await _authorizationService.GetActiveUserByUsernameAsync(userId) : null;

                bool isValidUser = user != null && user.PasswordHash == request.OldPassword;

                if (isValidUser)
                    await _authorizationService.UpdatePasswordAsync(user.ExtId, request.NewPassword);

                return new ResponseEntity<bool>
                {
                    Result = isValidUser,
                    StatusCode = !isValidGuid ? 401 : (user == null ? 404 : (isValidUser ? 200 : 401)),
                    Success = isValidUser,
                    Message = !isValidGuid
                        ? "Invalid user identity"
                        : (user == null
                            ? "User not found"
                            : (isValidUser
                                ? "Password changed successfully"
                                : "Old password is incorrect"))
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Error changing password: {ex.Message}",
                    Result = false
                };
            }
        }
    }
}
