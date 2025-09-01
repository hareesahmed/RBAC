using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.IRepository.RolesPermissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.RolesPermissions.QueryHandlers
{
    public class GetRolePermissionsByExtIdQueryHandler : IRequestHandler<GetRolePermissionsByExtIdQuery, ResponseEntity<RolePermission>>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;
        public GetRolePermissionsByExtIdQueryHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<ResponseEntity<RolePermission>> Handle(GetRolePermissionsByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _rolePermissionRepository.GetRolePermissionByExtIdAsync(request.ExtId);
            if (result == null)
            {
                return new ResponseEntity<RolePermission>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = $"RolePermission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<RolePermission>
            {
                Result = result,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "RolePermission retrieved successfully."
            };
        }
    }
}
