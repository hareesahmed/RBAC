using UserManagement.Application.Permissions.Commands;
using UserManagement.Domain.IRepository.Permissions;
using MediatR;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.Permissions.CommandHandlers
{
    public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, ResponseEntity<bool>>
    {
        private readonly IPermissionRepository _permissionRepository;

        public UpdatePermissionCommandHandler(IPermissionRepository permissionRepository) => _permissionRepository = permissionRepository;

        public async Task<ResponseEntity<bool>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {
            var entity = new Permission
            {
                ExtId = request.ExtId,
                ResourceId = request.ResourceId,
                Name = request.Name,
                Code = request.Code,
                Action = request.Action,
                Description = request.Description,
                IsSystemPermission = request.IsSystemPermission,
                CreatedAt =DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var response = await _permissionRepository.UpdatePermissionByExtIdAsync(entity);

            if (!response)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Permission updated successfully."
            };
        }
    }
}
