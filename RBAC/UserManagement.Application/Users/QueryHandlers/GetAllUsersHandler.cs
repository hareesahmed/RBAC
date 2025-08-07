using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Users.Queries;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.QueryHandlers
{
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, ResponseEntity<IEnumerable<User>>>
    {
        private readonly IUsersRepository _userRepo;

        public GetAllUsersHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<IEnumerable<User>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var user= await _userRepo.GetAllUsersAsync();
            if(user == null)
                throw new KeyNotFoundException("User not found");

            return new ResponseEntity<IEnumerable<User>>
            {
                Result = user,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Users retrieved successfully!"
            };
        }
    }

}
