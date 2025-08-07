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
            try {
                var isdeleted = await _userRoleRepository.DeleteUserRoleByExtId(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = true,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User Role deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error Deleting User Role: {ex.Message}"
                };
            }
        }
    }
}
