using Dapper;
using MediatR;
using MediatR;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.Handlers
{
	public class CreateUserCommandHandler : IRequestHandler<CreateUsersCommand, ResponseEntity<Guid>>
	{
		private readonly IUsersRepository _userRepo;

		public CreateUserCommandHandler(IUsersRepository userRepo)
		{
			_userRepo = userRepo;
		}

		public async Task<ResponseEntity<Guid>> Handle(CreateUsersCommand request, CancellationToken cancellationToken)
		{

				var user = new User
				{
					ExtId = Guid.NewGuid(),
					OrganizationId = request.OrganizationId,
					Username = request.Username,
					Email = request.Email,
					PasswordHash = request.PasswordHash,
					FirstName = request.FirstName,
					LastName = request.LastName,
					Phone = request.Phone,
					AvatarUrl = request.AvatarUrl,
					IsActive = true,
					IsVerified = false,
					CreatedBy = request.CreatedBy,
					UpdatedBy = request.CreatedBy,
					Preferences = request.Preferences
				};

            var result = await _userRepo.CreateUsersAsync(user);
            return new ResponseEntity<Guid>
            {
                Result = result,
				StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "User created successfully"
            };          
        }
	}

}
