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

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IAuthRepository _repo;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;

        public RegisterUserCommandHandler(IAuthRepository repo, IEmailService emailService, IJwtService jwtService)
        {
            _repo = repo;
            _emailService = emailService;
            _jwtService = jwtService;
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

            var token = _jwtService.GenerateEmailVerificationToken(userId);
            await _emailService.SendVerificationEmailAsync(user.Email, token);

            return userId;
        }
    }
}
