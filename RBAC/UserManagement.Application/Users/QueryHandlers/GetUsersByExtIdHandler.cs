using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetUsersByExtIdHandler : IRequestHandler<GetUsersByExtIdQuery, ResponseEntity<User>>
    {
        private readonly IUsersRepository _userRepo;
        public GetUsersByExtIdHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<User>> Handle(GetUsersByExtIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepo.GetUsersByExtIdAsync(request.ExtId);

            if (user == null)
            {
                return new ResponseEntity<User>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"User with ExtId '{request.ExtId}' not found!"
                };
            }

            return new ResponseEntity<User>
            {
                Result = user,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = $"User with ExtId '{request.ExtId}' retrieved successfully!"
            };
        }
    }
}
