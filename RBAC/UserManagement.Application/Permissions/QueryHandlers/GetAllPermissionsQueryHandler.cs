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
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, IEnumerable<Permission>>
    {
        private readonly IPermissionRepository _repository;
        public GetAllPermissionsQueryHandler(IPermissionRepository repository) => _repository = repository;

        public async Task<IEnumerable<Permission>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken) => await _repository.GetAllPermissionsAsync();
    }
}
