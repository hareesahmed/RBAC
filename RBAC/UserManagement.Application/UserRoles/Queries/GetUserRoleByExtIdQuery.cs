using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.UserRoles.Queries
{
    public record GetUserRoleByExtIdQuery(Guid extId) : IRequest<ResponseEntity<UserRole>>;
}
