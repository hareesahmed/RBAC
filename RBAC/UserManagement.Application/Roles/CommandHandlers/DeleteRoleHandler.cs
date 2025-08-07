using MediatR;
using UserManagement.Application.Roles.Commands;
using UserManagement.Domain.IRepository.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Roles.CommandHandlers
{
    public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, bool>
    {
        private readonly IRoleRepository _repository;

        public DeleteRoleHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteRoleByExtId(request.ExtId);
        }
    }
}
