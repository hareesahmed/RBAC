using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.RolesPermissions.CommandHandlers
{
    public class CreateRolePermissionCommandHandler : IRequestHandler<CreateRolePermissionCommand, ResponseEntity<Guid>>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public CreateRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var rolePermission = new RolePermission
            {
                ExtId = Guid.NewGuid(),
                RoleId = request.RoleId,
                PermissionId = request.PermissionId,
                GrantedBy = request.GrantedBy,
                GrantedAt = DateTime.UtcNow
            };

            var result = await _rolePermissionRepository.CreateRolePermissionAsync(rolePermission);

            return new ResponseEntity<Guid>
            {
                Result = result,
                StatusCode = StatusCodes.Status201Created,
                Success = true,
                Message = "RolePermission created successfully"
            };
        }
    }
}
