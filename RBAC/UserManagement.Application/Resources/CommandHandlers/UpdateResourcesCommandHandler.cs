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
    public class UpdateResourcesCommandHandler : IRequestHandler<UpdateResourcesCommand, ResponseEntity<bool>>
    {
        private readonly IResourcesRepository _resourcesRepository;

        public UpdateResourcesCommandHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<bool>> Handle(UpdateResourcesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Resource
                {
                    ExtId = request.ExtId,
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
                    CreatedAt = request.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _resourcesRepository.UpdateResourcesAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Resource updated successfully." : "Resource update failed or not found.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error updating resource: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
