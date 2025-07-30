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
    public class GetLoginDetailsQueryHandler : IRequestHandler<GetLoginDetailsQuery, ResponseEntity<LoginDTO>>
    {
        private readonly IUsersRepository _userRepository;

        public GetLoginDetailsQueryHandler(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResponseEntity<LoginDTO>> Handle(GetLoginDetailsQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<LoginDTO>();

            try
            {
                var dto = await _userRepository.GetLoginDetailsByUserIdAsync(request.UserId);
                response.Result = dto;
                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Login details fetched successfully.";
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Success = false;
                response.StatusCode = 500;
                response.Message = $"Error fetching login details: {ex.Message}";
            }
            return response;
        }
    }
}
