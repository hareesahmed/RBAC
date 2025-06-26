using MediatR;
using UserManagement.Application.Organizations.Commands;
using UserManagement.Domain.IRepository.Organizations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Organizations.CommandHandlers
{
    public class DeleteOrganizationCommandHandler : IRequestHandler<DeleteOrganizationCommand, bool>
    {
        private readonly IOrganizationRepository _repository;
        public DeleteOrganizationCommandHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken) =>
            await _repository.DeleteOrganizationAsync(request.ExtId);
    }

}
