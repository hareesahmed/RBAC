using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.RolesPermissions.QueryHandlers
{
    public class GetRolePermissionsByExtIdQueryHandler : IRequestHandler<GetRolePermissionsByExtIdQuery, ResponseEntity<RolePermission>>
    {
        private readonly IRolePermissionRepository _repository;

        public GetRolePermissionsByExtIdQueryHandler(IRolePermissionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<RolePermission>> Handle(GetRolePermissionsByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetRolePermissionByExtIdAsync(request.ExtId);
            if (result == null)
            {
                return new ResponseEntity<RolePermission>
                {
                    Result = null,
                    StatusCode = 404,
                    Success = false,
                    Message = $"RolePermission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<RolePermission>
            {
                Result = result,
                StatusCode = 200,
                Success = true,
                Message = "RolePermission retrieved successfully."
            };
        }
    }
}
