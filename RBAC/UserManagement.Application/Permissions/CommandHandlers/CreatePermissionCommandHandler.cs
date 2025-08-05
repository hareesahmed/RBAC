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

    public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, ResponseEntity<Guid>>
    {
        private readonly IPermissionRepository _repository;
        public CreatePermissionCommandHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Guid>> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            var entity = new Permission
            {
                ExtId = Guid.NewGuid(),
                ResourceId = request.ResourceId,
                Name = request.Name,
                Code = request.Code,
                Action = request.Action,
                Description = request.Description,
                IsSystemPermission = request.IsSystemPermission,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await _repository.CreatePermissionAsync(entity);

            return new ResponseEntity<Guid>
            {
                Result = result,
                StatusCode = 201,
                Success = true,
                Message = "Permission created successfully"
            };
        }
    }
}
