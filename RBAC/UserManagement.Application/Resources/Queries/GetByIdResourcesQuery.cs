using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Resources.Queries
{
    public record GetByIdResourcesQuery:IRequest<ResponseEntity<Resource?>>
    {
        public Guid ExtId { get; set; }
    }
}
