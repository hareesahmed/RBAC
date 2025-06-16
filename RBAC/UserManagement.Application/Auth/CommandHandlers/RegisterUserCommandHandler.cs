using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Npgsql;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.IRepository.UserRoles;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IAuthRepository _repo;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        private readonly IUserRoleRepository _roleRepository;

        public RegisterUserCommandHandler(IAuthRepository repo, IEmailService emailService, IJwtService jwtService, IUserRoleRepository userRoleRepository)
        {
            _repo = repo;
            _emailService = emailService;
            _jwtService = jwtService;
            _roleRepository = userRoleRepository;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                organization_id = request.OrganizationId,
                Username = request.Username,
                Email = request.Email,
                password_hash = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                AvatarUrl = request.AvatarUrl,
                CreatedBy = request.CreatedBy
            };

            var userId = await _repo.RegisterUserAsync(user);
            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RoleId = Guid.Parse("22222222-2222-2222-2222-222222222222"), // user role
                AssignedAt = DateTime.UtcNow,
                AssignedBy = null,
                ExpiresAt = null,
                IsActive = true,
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
