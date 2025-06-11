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
    public class GetAllOrganizationsQueryHandler : IRequestHandler<GetAllOrganizationsQuery, IEnumerable<Organization>>
    {
        private readonly IOrganizationRepository _repository;
        public GetAllOrganizationsQueryHandler(IOrganizationRepository repository) => _repository = repository;

        public async Task<IEnumerable<Organization>> Handle(GetAllOrganizationsQuery request, CancellationToken cancellationToken) =>
            await _repository.GetAllOrganizationAsync();
    }

}
