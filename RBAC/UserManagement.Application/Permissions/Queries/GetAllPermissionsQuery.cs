using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Permissions.Queries
{
    public record GetAllPermissionsQuery : IRequest<ResponseEntity<IEnumerable<Permission>>> { }
}
