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
    public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, bool>
    {
        private readonly IPermissionRepository _repository;
        public UpdatePermissionCommandHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<bool> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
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
                CreatedAt= request.CreatedAt,
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.UpdatePermissionAsync(entity);
        }
    }

}
