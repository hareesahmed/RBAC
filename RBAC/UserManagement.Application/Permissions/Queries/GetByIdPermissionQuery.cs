using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.Queries
{
    public record GetByExtIdPermissionQuery : IRequest<ResponseEntity<Permission>>
    {
        public Guid ExtId { get; set; }
    }
}
