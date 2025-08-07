using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.Handlers
{
	public class CreateUserCommandHandler : IRequestHandler<CreateUsersCommand, ResponseEntity<Guid>>
	{
		private readonly IUsersRepository _userRepository;

		public CreateUserCommandHandler(IUsersRepository userRepository)
		{
			_userRepository = userRepository;
		}

        public async Task<ResponseEntity<Guid>> Handle(CreateUsersCommand request, CancellationToken cancellationToken)
        {
            try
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

                var result = await _userRepository.CreateUsersAsync(user);
                return new ResponseEntity<Guid>
                {
                    Result = result,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "User created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating user: {ex.Message}"
                };

            }
        }
	}

}
