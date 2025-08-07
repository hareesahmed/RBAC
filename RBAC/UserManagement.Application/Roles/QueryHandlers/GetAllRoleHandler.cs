using MediatR;
using UserManagement.Application.Roles.Commands;
using UserManagement.Application.Roles.Queries;
using UserManagement.Domain.IRepository.Roles;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Roles.QueryHandlers
{
    public class GetAllRoleHandler : IRequestHandler<GetAllRoleQuery, IEnumerable<Role>>
    {
        private readonly IRoleRepository _repository;

        public GetAllRoleHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Role>> Handle(GetAllRoleQuery request, CancellationToken cancellationToken)
        {
           return await _repository.GetAllRole();
        }
    }
}
