using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Users.Commands;
using UserManagement.Domain.IRepository.Users;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Users.Handlers
{
    public class DeleteUsersCommandHandler : IRequestHandler<DeleteUserCommand, ResponseEntity<bool>>
    {
        private readonly IUsersRepository _userRepo;

        public DeleteUsersCommandHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                ExtId = request.ExtId

            };

            var deleted = await _userRepo.DeleteUsersAsync(user.ExtId);
          
            return new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "User deleted successfully"
            };
        }
    }

}
