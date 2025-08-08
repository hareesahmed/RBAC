using AuthenticationMiddleware.Services;
using Dapper;
using JWTMiddleware.Auth.Command;
using MediatR;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace JWTMiddleware.Auth.CommandHandler
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, ResponseEntity<int>>
    {
        private readonly IAuthorizationService _repo;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly IUserRoleRepository _roleRepository;

        public RegisterUserCommandHandler(
            IAuthorizationService repo,
            IEmailService emailService,
            IJwtService jwtService,
            IUserRoleRepository userRoleRepository)
        {
            _repo = repo;
            _emailService = emailService;
            _jwtService = jwtService;
            _roleRepository = userRoleRepository;
        }

        public async Task<ResponseEntity<int>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<int>();

            try
            {
                // Create User
                var user = new User
                {
                    OrganizationId = request.OrganizationId,
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = request.Password, 
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Phone = request.Phone,
                    AvatarUrl = request.AvatarUrl,
                    CreatedBy = request.CreatedBy
                };

                var userId = await _repo.RegisterUserAsync(user);

                var userRole = new UserRole
                {
                    ExtId = Guid.NewGuid(),
                    UserId = userId,
                    RoleId = 5,
                    AssignedAt = DateTime.UtcNow,
                    AssignmentContext = "{}",
                    IsDeleted = false
                };

                await _roleRepository.InsertUserRoleAsync(userRole);

                // Send email verification
                var token = _jwtService.GenerateEmailVerificationToken(userId);
                await _emailService.SendVerificationEmailAsync(user.Email, token);

                response.Result = userId;
                response.StatusCode = 200;
                response.Success = true;
                response.Message = "You are registered successfully. Please verify your email to activate your account.";
            }
            catch (ArgumentException ex)
            {
                response.StatusCode = 400;
                response.Success = false;
                response.Message = ex.Message;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Success = false;
                response.Message = "An unexpected error occurred: " + ex.Message;
            }

            return response;
        }
    }
}
