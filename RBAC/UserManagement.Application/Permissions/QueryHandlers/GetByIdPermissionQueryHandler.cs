using MediatR;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Domain.IRepository.Permissions;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Permissions.QueryHandlers
{
    public class GetByIdPermissionQueryHandler : IRequestHandler<GetByIdPermissionQuery, Permission?>
    {
        private readonly IPermissionRepository _repository;
        public GetByIdPermissionQueryHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<Permission?> Handle(GetByIdPermissionQuery request, CancellationToken cancellationToken) =>
            await _repository.GetPermissionByIdAsync(request.ExtId);
    }
}
