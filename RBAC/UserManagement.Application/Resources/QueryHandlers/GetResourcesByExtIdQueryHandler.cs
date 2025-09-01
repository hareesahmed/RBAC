using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Resources.QueryHandlers
{
    public class GetResourcesByExtIdQueryHandler : IRequestHandler<GetResourcesByExtIdQuery, ResponseEntity<Resource?>>
    {
        private readonly IResourcesRepository _resourcesRepository;
        public GetResourcesByExtIdQueryHandler(IResourcesRepository resourcesRepository) =>
            _resourcesRepository = resourcesRepository;

        public async Task<ResponseEntity<Resource?>> Handle(GetResourcesByExtIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _resourcesRepository.GetResourceByExtIdAsync(request.ExtId);

            if (response == null)
            {
                return new ResponseEntity<Resource?>
                {
                    Result = null,
                    Success = false,
                    Message = "Resource not found.",
                    StatusCode = StatusCodes.Status404NotFound
                };
            }

            return new ResponseEntity<Resource?>
            {
                Result = response,
                Success = true,
                Message = "Resource found.",
                StatusCode = StatusCodes.Status200OK
            };
        }
    }
}
