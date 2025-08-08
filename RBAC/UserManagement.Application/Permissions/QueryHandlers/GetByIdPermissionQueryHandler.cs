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
    public class GetByIdPermissionQueryHandler : IRequestHandler<GetByExtIdPermissionQuery, ResponseEntity<Permission>>
    {
        private readonly IPermissionRepository _repository;

        public GetByIdPermissionQueryHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Permission>> Handle(GetByExtIdPermissionQuery request, CancellationToken cancellationToken)
        {
            var permission = await _repository.GetPermissionByExtIdAsync(request.ExtId);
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
