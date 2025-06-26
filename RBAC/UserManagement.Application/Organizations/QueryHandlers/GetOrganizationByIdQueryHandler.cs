using MediatR;
using UserManagement.Application.Organizations.Queries;
using UserManagement.Domain.IRepository.Organizations;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Organizations.QueryHandlers
{
    public class GetOrganizationByIdQueryHandler : IRequestHandler<GetOrganizationByIdQuery, Organization>
    {
        private readonly IOrganizationRepository _repository;
        public GetOrganizationByIdQueryHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<Organization?> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken) =>
            await _repository.GetByIdOrganizationAsync(request.ExtId);
    }

}
