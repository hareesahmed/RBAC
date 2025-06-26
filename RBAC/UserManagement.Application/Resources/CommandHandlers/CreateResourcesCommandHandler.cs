using MediatR;
using UserManagement.Application.Resources.Commands;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Resources.CommandHandlers
{
    public class CreateResourcesCommandHandler:IRequestHandler<CreateResourcesCommand,Guid>
    {
        private readonly IResourcesRepository _resourcesRepository;
        public CreateResourcesCommandHandler(IResourcesRepository resourcesRepository)=>
           _resourcesRepository = resourcesRepository;
        
        public async Task<Guid> Handle(CreateResourcesCommand request,CancellationToken cancellationToken)
        {
            var entity = new Resource
            {
               ExtId= Guid.NewGuid(),
               MicroserviceId=request.MicroserviceId,
               ScreenId=request.ScreenId,
               Name=request.Name,
               Code=request.Code,
               ResourceType=request.ResourceType,
               ResourcePath=request.ResourcePath,
               HttpMethod=request.HttpMethod,
               Description=request.Description,
               IsProtected=request.IsProtected,
               ParentResourceId=request.ParentResourceId,
               Metadata=request.Metadata,
               CreatedAt= DateTime.UtcNow,
               UpdatedAt=DateTime.UtcNow
            };
            return await _resourcesRepository.CreateResourcesAsync(entity);
        }

    }
}
