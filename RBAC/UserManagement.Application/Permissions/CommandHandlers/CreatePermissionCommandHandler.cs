using UserManagement.Application.Permissions.Commands;
using UserManagement.Domain.IRepository.Permissions;
using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.CommandHandlers
{
    public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, ResponseEntity<Guid>>
    {
        private readonly IPermissionRepository _permissionRepository;
        public CreatePermissionCommandHandler(IPermissionRepository repository) => _permissionRepository = repository;

        public async Task<ResponseEntity<Guid>> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var permissionEntity = new Permission
                {
                    ExtId = Guid.NewGuid(),
                    ResourceId = request.ResourceId,
                    Name = request.Name,
                    Code = request.Code,
                    Action = request.Action,
                    Description = request.Description,
                    IsSystemPermission = request.IsSystemPermission,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var response = await _permissionRepository.CreatePermissionAsync(permissionEntity);

                return new ResponseEntity<Guid>
                {
                    Result = response,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Permission created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Failed to create permission. Error: {ex.Message}"
                };

            }
        }
    }
}
