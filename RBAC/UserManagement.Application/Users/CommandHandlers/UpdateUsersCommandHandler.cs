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
    public class UpdateUsersCommandHandler : IRequestHandler<UpdateUsersCommand, ResponseEntity<bool>>
    {
        private readonly IUsersRepository _userRepo;

        public UpdateUsersCommandHandler(IUsersRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                ExtId = request.ExtId,
                OrganizationId = request.OrganizationId,
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                AvatarUrl = request.AvatarUrl,
                UpdatedBy = request.UpdatedBy,
                Preferences = request.Preferences
            };

             await _userRepo.UpdateUsersAsync(user);
       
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
