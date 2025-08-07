using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Roles.Commands;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Roles.CommandHandlers
{
    public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, ResponseEntity<bool>>
    {
        private readonly IRoleRepository _roleRepository;

        public UpdateRoleHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updatedRole = new Role
                {
                    ExtId = request.ExtId,
                    OrganizationId = request.OrganizationId,
                    Name = request.Name,
                    Code = request.Code,
                    Description = request.Description,
                    RoleType = request.RoleType,
                    IsActive = request.IsActive,
                    IsSystemRole = request.IsSystemRole,
                    ParentRoleId = request.ParentRoleId,
                    UpdatedBy = request.UpdatedBy 
                };

                var result = await _roleRepository.UpdateRoleAsync(updatedRole);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Role updated successfully." : "Role not found or update failed.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error deleting role: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }

}
