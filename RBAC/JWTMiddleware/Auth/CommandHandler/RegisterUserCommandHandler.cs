using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Npgsql;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.UserRoles;
using JWTMiddleware.Auth.Command;
using AuthenticationMiddleware.Services;

namespace JWTMiddleware.Auth.CommandHandler
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly IAuthorizationService _repo;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly IUserRoleRepository _roleRepository;

        public RegisterUserCommandHandler(IAuthorizationService repo, IEmailService emailService, IJwtService jwtService, IUserRoleRepository userRoleRepository)
        {
            _repo = repo;
            _emailService = emailService;
            _jwtService = jwtService;
            _roleRepository = userRoleRepository;
        }

        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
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
                RoleId = 5, // user role
                AssignedAt = DateTime.UtcNow,
                AssignedBy = null,
                ExpiresAt = null,
                AssignmentContext = "{}",
                IsDeleted = false,
                DeletedAt = null
            };

            await _roleRepository.InsertUserRoleAsync(userRole);
            var token = _jwtService.GenerateEmailVerificationToken(userId);
            await _emailService.SendVerificationEmailAsync(user.Email, token);

            return userId;
        }
    }
}
