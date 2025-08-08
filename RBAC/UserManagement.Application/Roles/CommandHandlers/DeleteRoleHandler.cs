using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Roles.Commands;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.CommandHandlers
{
    public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, ResponseEntity<bool>>
    {
        private readonly IRoleRepository _roleRepository;
        public DeleteRoleHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _roleRepository.DeleteRoleByExtId(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = response,
                    Success = response,
                    StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                    Message = response ? "Role deleted successfully" : "Role not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Role: {ex.Message}"
                };
            }
        }
    }
}
