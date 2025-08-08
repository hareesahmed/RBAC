using MediatR;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.QueryHandlers
{
    public class GetByIdPermissionQueryHandler : IRequestHandler<GetByExtIdPermissionQuery, ResponseEntity<Permission>>
    {
        private readonly IPermissionRepository _permissionRepository;
        public GetByIdPermissionQueryHandler(IPermissionRepository permissionRepository) => _permissionRepository = permissionRepository;

        public async Task<ResponseEntity<Permission>> Handle(GetByExtIdPermissionQuery request, CancellationToken cancellationToken)
        {
            var permission = await _permissionRepository.GetPermissionByExtIdAsync(request.ExtId);
            if (permission == null)
            {
                return new ResponseEntity<Permission>
                {
                    Result = null,
                    StatusCode = 404,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<Permission>
            {
                Result = permission,
                StatusCode = 200,
                Success = true,
                Message = "Permission retrieved successfully."
            };
        }
    }
}
