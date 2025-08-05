using MediatR;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Permissions.CommandHandlers
{
    using MediatR;
    using UserManagement.Domain.IRepository;
    using UserManagement.Domain.Models.Common;
    using UserManagement.Domain.Models.Entity;

    public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, ResponseEntity<bool>>
    {
        private readonly IPermissionRepository _repository;

        public UpdatePermissionCommandHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {
            var entity = new Permission
            {
                ExtId = request.ExtId,
                ResourceId = request.ResourceId,
                Name = request.Name,
                Code = request.Code,
                Action = request.Action,
                Description = request.Description,
                IsSystemPermission = request.IsSystemPermission,
                CreatedAt = request.CreatedAt,
                UpdatedAt = DateTime.UtcNow
            };

            var isUpdated = await _repository.UpdatePermissionAsync(entity);

            if (!isUpdated)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 404,
                    Success = false,
                    Message = $"Permission with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                StatusCode = 200,
                Success = true,
                Message = "Permission updated successfully."
            };
        }
    }
}
