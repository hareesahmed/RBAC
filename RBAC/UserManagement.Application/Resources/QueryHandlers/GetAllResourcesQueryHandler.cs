using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Resources.QueryHandlers
{
    public class GetAllResourcesQueryHandler : IRequestHandler<GetAllResourcesQuery, ResponseEntity<IEnumerable<Resource>>>
    {
        private readonly IResourcesRepository _resourcesRepository;

        public GetAllResourcesQueryHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<IEnumerable<Resource>>> Handle(GetAllResourcesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _resourcesRepository.GetAllResourcesAsync();
                    return new ResponseEntity<IEnumerable<Resource>>
                    {
                        Result = result,
                        Success = true,
                        Message = "Resources fetched successfully.",
                        StatusCode = StatusCodes.Status200OK
                    };               
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Resource>>
                {
                    Result = Enumerable.Empty<Resource>(),
                    Success = false,
                    Message = $"Error fetching resources: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
