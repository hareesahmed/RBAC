using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetLoginDetailsQueryHandler
        : IRequestHandler<GetLoginDetailsQuery, ResponseEntity<LoginDTO>>
    {
        private readonly IUsersRepository _userRepository;

        public GetLoginDetailsQueryHandler(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResponseEntity<LoginDTO>> Handle(GetLoginDetailsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.UserId == Guid.Empty)
                {
                    return new ResponseEntity<LoginDTO>
                    {
                        Success = false,
                        StatusCode = 400,
                        Message = "Invalid user ID in token."
                    };
                }

                var dto = await _userRepository.GetLoginDetailsByUserIdAsync(request.UserId);
                return new ResponseEntity<LoginDTO>
                {
                    Result = dto,
                    StatusCode = dto != null ? 200 : 404,
                    Success = dto != null,
                    Message = dto != null ? "Login details fetched successfully." : "User not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<LoginDTO>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Error fetching login details: {ex.Message}"
                };
            }
        }
    }
}
