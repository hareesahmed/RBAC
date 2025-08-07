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
    public class GetByIdResourcesQueryHandler : IRequestHandler<GetByIdResourcesQuery, ResponseEntity<Resource?>>
    {
        private readonly IResourcesRepository _resourcesRepository;

        public GetByIdResourcesQueryHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<Resource?>> Handle(GetByIdResourcesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _resourcesRepository.GetResourceByExtIdAsync(request.ExtId);

                return result != null
                    ? new ResponseEntity<Resource?>
                    {
                        Result = result,
                        Success = true,
                        Message = "Resource found.",
                        StatusCode = StatusCodes.Status200OK
                    }
                    : new ResponseEntity<Resource?>
                    {
                        Result = null,
                        Success = false,
                        Message = "Resource not found.",
                        StatusCode = StatusCodes.Status404NotFound
                    };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Resource?>
                {
                    Result = null,
                    Success = false,
                    Message = $"Error retrieving resource: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
