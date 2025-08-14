using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Queries
{
    public record GetRoleByUserNameQuery(string userName) : IRequest<ResponseEntity<List<string>>>;
}
