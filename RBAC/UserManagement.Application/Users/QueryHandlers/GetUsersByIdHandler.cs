using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetUsersByIdHandler : IRequestHandler<GetUsersByIdQuery, ResponseEntity<User>>
    {
        private readonly IUsersRepository _userRepo;
        public GetUsersByIdHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<User>> Handle(GetUsersByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepo.GetUsersByExtIdAsync(request.ExtId);

                return new ResponseEntity<User>
                {
                    Result = user,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = user != null ? $"Users with {request.ExtId} retrieved!" : $"Users with {request.ExtId} not found!"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<User>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving users: {ex.Message}"
                };
            }

        }
    }

}
