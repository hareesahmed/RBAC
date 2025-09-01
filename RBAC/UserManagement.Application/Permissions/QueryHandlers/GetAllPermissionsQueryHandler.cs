using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.QueryHandlers
{
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, ResponseEntity<IEnumerable<Permission>>>
    {
        private readonly IPermissionRepository _permissionRepository;
        public GetAllPermissionsQueryHandler(IPermissionRepository permissionRepository) => _permissionRepository = permissionRepository;

        public async Task<ResponseEntity<IEnumerable<Permission>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _permissionRepository.GetAllPermissionsAsync();

            return new ResponseEntity<IEnumerable<Permission>>
            {
                Result = permissions,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Permissions retrieved successfully."
            };
        }
    }
}
