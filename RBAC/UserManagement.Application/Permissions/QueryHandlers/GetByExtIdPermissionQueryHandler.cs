using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.QueryHandlers
{
    public class GetByExtIdPermissionQueryHandler : IRequestHandler<GetByExtIdPermissionQuery, ResponseEntity<Permission>>
    {
        private readonly IPermissionRepository _permissionRepository;
        public GetByExtIdPermissionQueryHandler(IPermissionRepository permissionRepository) => _permissionRepository = permissionRepository;

        public async Task<ResponseEntity<Permission>> Handle(GetByExtIdPermissionQuery request, CancellationToken cancellationToken)
        {
            var permission = await _permissionRepository.GetPermissionByExtIdAsync(request.ExtId);
            if (permission == null)
            {
                return new ResponseEntity<Permission>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<Permission>
            {
                Result = permission,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Permission retrieved successfully."
            };
        }
    }
}
