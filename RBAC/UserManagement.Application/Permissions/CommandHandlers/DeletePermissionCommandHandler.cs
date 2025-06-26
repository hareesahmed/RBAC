using MediatR;
using UserManagement.Application.Permissions.Commands;
using UserManagement.Domain.IRepository.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Permissions.CommandHandlers
{
    public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, bool>
    {
        private readonly IPermissionRepository _repository;
        public DeletePermissionCommandHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeletePermissionCommand request, CancellationToken cancellationToken) =>
            await _repository.DeletePermissionAsync(request.ExtId);
    }

}
