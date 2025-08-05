using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.UserRoles.CommandHandlers
{
    public class DeleteUserRoleHandler : IRequestHandler<DeleteUserRoleCommand, ResponseEntity<bool>>
    {
        private readonly IUserRoleRepository _repository;

        public DeleteUserRoleHandler(IUserRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
        {
            var isdeleted= await _repository.DeleteUserRole(request.ExtId);
            if (!isdeleted)
            {                
                    throw new KeyNotFoundException("User not found or already deleted");                
            }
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
