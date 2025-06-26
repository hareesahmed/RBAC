using MediatR;
using UserManagement.Application.Resources.Commands;
using UserManagement.Domain.IRepository.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Resources.CommandHandlers
{
    public class DeleteResourcesCommandHandler:IRequestHandler<DeleteResourcesCommand,bool>
    {
        private readonly IResourcesRepository _resourcesRepository;
        public DeleteResourcesCommandHandler(IResourcesRepository resourcesRepository) =>
           _resourcesRepository = resourcesRepository;

        public async Task<bool> Handle(DeleteResourcesCommand command, CancellationToken cancellationToken) => await _resourcesRepository.DeleteResourcesAsync(command.ExtId);
    }
}
