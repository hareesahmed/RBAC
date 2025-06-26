using MediatR;
using UserManagement.Application.Permissions.Queries;
using UserManagement.Application.Resources.Queries;
using UserManagement.Domain.IRepository.Resources;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Resources.QueryHandlers
{
    public class GetByIdResourcesQueryHandler:IRequestHandler<GetByIdResourcesQuery,Resource>
    {
        private readonly IResourcesRepository _resourcesRepository;
        public GetByIdResourcesQueryHandler(IResourcesRepository resourcesRepository)
        {
            _resourcesRepository = resourcesRepository;
        }
        public async Task<Resource?> Handle(GetByIdResourcesQuery request, CancellationToken cancellationToken) =>
            await _resourcesRepository.GetByIdResourcesAsync(request.ExtId);
    }
}
