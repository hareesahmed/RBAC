using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Resources.Commands;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Resources.CommandHandlers
{
    public class CreateResourcesCommandHandler : IRequestHandler<CreateResourcesCommand, ResponseEntity<Guid>>
    {
        private readonly IResourcesRepository _resourcesRepository;

        public CreateResourcesCommandHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<Guid>> Handle(CreateResourcesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Resource
                {
                    ExtId = Guid.NewGuid(),
                    MicroserviceId = request.MicroserviceId,
                    ScreenId = request.ScreenId,
                    Name = request.Name,
                    Code = request.Code,
                    ResourceType = request.ResourceType,
                    ResourcePath = request.ResourcePath,
                    HttpMethod = request.HttpMethod,
                    Description = request.Description,
                    IsProtected = request.IsProtected,
                    ParentResourceId = request.ParentResourceId,
                    Metadata = request.Metadata,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _resourcesRepository.CreateResourcesAsync(entity);

                return new ResponseEntity<Guid>
                {
                    Result = result,
                    Success = true,
                    Message = "Resource created successfully",
                    StatusCode = StatusCodes.Status201Created
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    Success = false,
                    Message = $"Error creating resource: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
