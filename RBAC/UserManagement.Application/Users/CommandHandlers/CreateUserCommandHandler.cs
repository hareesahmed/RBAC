using MediatR;
using UserManagement.Domain.IRepository.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MediatR;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.Handlers
{
	public class CreateUserCommandHandler : IRequestHandler<CreateUsersCommand, Guid>
	{
		private readonly IUsersRepository _userRepo;

		public CreateUserCommandHandler(IUsersRepository userRepo)
		{
			_userRepo = userRepo;
		}

		public async Task<Guid> Handle(CreateUsersCommand request, CancellationToken cancellationToken)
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

			return await _userRepo.CreateUsersAsync(user);
		}
	}

}
