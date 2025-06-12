using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain;
using UserManagement.Domain.DTO;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Responses;
using UserManagement.Infrastructure.DbConnection;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Helper;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, ResponseEntity<LoginResponse>>
    {
        private readonly IConfiguration _config;
        private readonly IAuthRepository AuthRepository;
        private readonly DapperContext Dappercontext;

        public LoginUserHandler(IConfiguration config, DapperContext context, IAuthRepository Repository)
        {
            _config = config;
            Dappercontext = context;
            AuthRepository = Repository;
        }
        public async Task<ResponseEntity<LoginResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            using var connection = Dappercontext.CreateConnection();

            // Get user by username (for status checks)
            var user = await AuthRepository.GetUserByUsernameAsync(request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.password_hash))
            {
                return new ResponseEntity<LoginResponse>
                {
                    StatusCode = 401,
                    Success = false,
                    Message = "Invalid username or password."
                };
            }

            // Check if the email is verified
            if (!user.is_verified)
            {
                return new ResponseEntity<LoginResponse>
                {
                    StatusCode = 401,
                    Success = false,
                    Message = "Email is not verified. Please verify your email first."
                };
            }

            // Validate credentials and role
            var result = await AuthRepository.ValidateUserAsync(request.Username, user.password_hash, request.SelectedRole);

            if (result == null)
            {
                int newAttempts = user.failed_login_attempts + 1;
                DateTime? lockUntil = null;

                if (newAttempts >= 5)
                    lockUntil = DateTime.UtcNow.AddMinutes(5);

                await AuthRepository.UpdateFailedLoginAsync(user.id, newAttempts, lockUntil);

                return new ResponseEntity<LoginResponse>
                {
                    StatusCode = 401,
                    Success = false,
                    Message = "Invalid username or password."
                };
            }

            // Reset failed attempts after successful login
            await AuthRepository.ResetFailedLoginAsync(result.user_id);

            var jwt = JwtHelper.GenerateJwt(result.username, request.SelectedRole, _config);

            var loginResponse = new LoginResponse
            {
                Token = jwt,
                Role = request.SelectedRole,
                UserName = result.username,
                UserId = result.user_id
            };

            var principal = JwtHelper.GetPrincipalFromExpiredToken(jwt, _config);
            if (principal == null)
                throw new SecurityTokenException("Invalid refresh token");

            var username = principal.Identity?.Name;
            var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            var refreshToken = JwtHelper.GenerateJwt(username!, roleClaim!, _config);
           Guid sessionId = await AuthRepository.CreateUserSessionAsync(result.user_id, jwt, refreshToken);
            await AuthRepository.RbacAuditlog(user.organization_id, result.user_id, "NewSession", sessionId);

            return new ResponseEntity<LoginResponse>
            {
                Result = loginResponse,
                StatusCode = 200,
                Success = true,
                Message = "Login successful."
            };
        }
    }
}
