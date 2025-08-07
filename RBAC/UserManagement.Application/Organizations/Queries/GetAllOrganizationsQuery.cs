using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Queries
{
    public class GetAllOrganizationsQuery : IRequest<ResponseEntity<IEnumerable<Organization>>> { }

}
