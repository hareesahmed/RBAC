using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using UserManagement.Application.Auth.Commands;
using UserManagement.Domain.IRepository.Auth;
using UserManagement.Domain.Models.Entity;
using UserManagement.Infrastructure.IRepository.Auth;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Auth.CommandHandlers
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly IAuthRepository _authRepository;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(IAuthRepository authRepository, IJwtService jwtService)
        {
            _authRepository = authRepository;
            _jwtService = jwtService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _authRepository.GetActiveUserByUsernameAsync(request.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials");
            if (!user.IsVerified)
                throw new UnauthorizedAccessException("Email is not verified. Please verify your email first.");

            var roles = await _authRepository.GetRolesByUserIdAsync(user.ExtId);

            return _jwtService.GenerateLoginToken(user, roles);
        }
    }
}
