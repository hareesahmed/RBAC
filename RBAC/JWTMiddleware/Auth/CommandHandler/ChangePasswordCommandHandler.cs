using AuthenticationMiddleware.Services;
using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace JWTMiddleware.Auth.CommandHandler
{
    public class ChangePasswordCommandHandler
        : IRequestHandler<ChangePasswordCommand, ResponseEntity<bool>>
    {
        private readonly IAuthorizationService _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangePasswordCommandHandler(
            IAuthorizationService userRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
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

                if (!Guid.TryParse(userIdStr, out var userId))
                {
                    return new ResponseEntity<bool>
                    {
                        Success = false,
                        StatusCode = 401,
                        Message = "Invalid user identity",
                        Result = false
                    };
                }

                var user = await _userRepository.GetActiveUserByUsernameAsync(userId);
                if (user == null)
                {
                    return new ResponseEntity<bool>
                    {
                        Success = false,
                        StatusCode = 404,
                        Message = "User not found",
                        Result = false
                    };
                }

                if (user.PasswordHash != request.OldPassword)
                {
                    return new ResponseEntity<bool>
                    {
                        Success = false,
                        StatusCode = 401,
                        Message = "Old password is incorrect",
                        Result = false
                    };
                }

                await _userRepository.UpdatePasswordAsync(user.ExtId, request.NewPassword);

                return new ResponseEntity<bool>
                {
                    Success = true,
                    StatusCode = 200,
                    Message = "Password changed successfully",
                    Result = true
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
