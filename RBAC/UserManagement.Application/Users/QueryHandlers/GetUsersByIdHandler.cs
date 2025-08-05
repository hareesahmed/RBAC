using MediatR;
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
    public class GetUsersByIdHandler : IRequestHandler<GetUsersByIdQuery, ResponseEntity<User>>
    {
        private readonly IUsersRepository _userRepo;

        public GetUsersByIdHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<User>> Handle(GetUsersByIdQuery request, CancellationToken cancellationToken)
        {
            var user= await _userRepo.GetByIdUsersAsync(request.ExtId);
            if( user == null)
            { 
                throw new KeyNotFoundException("User not found");
            }

            return new ResponseEntity<User>
            {
                Result = user,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Success"
            };


        }
    }

}
