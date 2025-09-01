using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetLoginDetailsQueryHandler : IRequestHandler<GetLoginDetailsQuery, ResponseEntity<LoginDTO>>
    {
        private readonly IUsersRepository _userRepository;
        public GetLoginDetailsQueryHandler(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResponseEntity<LoginDTO>> Handle(GetLoginDetailsQuery request, CancellationToken cancellationToken)
        {
            var response = await _userRepository.GetLoginDetailsByUserExtIdAsync(request.UserId);

            if (response == null)
            {
                return new ResponseEntity<LoginDTO>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Login details not found."
                };
            }

            return new ResponseEntity<LoginDTO>
            {
                Result = response,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Login details fetched successfully."
            };
        }
    }
}
