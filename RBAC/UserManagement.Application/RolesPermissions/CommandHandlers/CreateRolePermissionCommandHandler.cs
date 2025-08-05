using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.RolesPermissions.Commands;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.RolesPermissions.CommandHandlers
{
    public class CreateRolePermissionCommandHandler : IRequestHandler<CreateRolePermissionCommand, ResponseEntity<Guid>>
    {
        private readonly IRolePermissionRepository _repository;

        public CreateRolePermissionCommandHandler(IRolePermissionRepository repository)
        {
            _repository = repository;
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

            var result = await _repository.CreateRolePermissionAsync(rolePermission);

            return new ResponseEntity<Guid>
            {
                Result = result,
                StatusCode = 201,
                Success = true,
                Message = "RolePermission created successfully"
            };
        }
    }

}
