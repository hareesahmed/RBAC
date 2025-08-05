using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.QueryHandlers
{
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, ResponseEntity<IEnumerable<Permission>>>
    {
        private readonly IPermissionRepository _repository;

        public GetAllPermissionsQueryHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<ResponseEntity<IEnumerable<Permission>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _repository.GetAllPermissionsAsync();

            return new ResponseEntity<IEnumerable<Permission>>
            {
                Result = permissions,
                StatusCode = 200,
                Success = true,
                Message = "Permissions retrieved successfully."
            };
        }
    }
}
