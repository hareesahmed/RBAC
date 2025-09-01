using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.UserRoles.Commands;
using UserManagement.Domain.IRepository.UserRoles;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.UserRoles.CommandHandlers
{
    public class DeleteUserRoleHandler : IRequestHandler<DeleteUserRoleCommand, ResponseEntity<bool>>
    {
        private readonly IUserRoleRepository _userRoleRepository;
        public DeleteUserRoleHandler(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
        {
            var isDeleted = await _userRoleRepository.DeleteUserRoleByExtId(request.ExtId);

            return new ResponseEntity<bool>
            {
                Result = isDeleted,
                Success = isDeleted,
                StatusCode = isDeleted ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                Message = isDeleted ? "User Role deleted successfully" : $"User Role with ID '{request.ExtId}' not found."
            };
        }
    }
}
