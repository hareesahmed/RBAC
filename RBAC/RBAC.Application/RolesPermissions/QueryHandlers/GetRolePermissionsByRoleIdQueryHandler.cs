using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Domain.IRepository.RolesPermissions;

namespace UserManagement.Application.RolesPermissions.QueryHandlers
{
    public class GetRolePermissionsByRoleIdQueryHandler : IRequestHandler<GetRolePermissionsByRoleIdQuery, IEnumerable<RolePermission>>
    {
        private readonly IRolePermissionRep _repository;

        public GetRolePermissionsByRoleIdQueryHandler(IRolePermissionRep repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RolePermission>> Handle(GetRolePermissionsByRoleIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByRoleIdAsync(request.RoleId);
        }
    }

}
