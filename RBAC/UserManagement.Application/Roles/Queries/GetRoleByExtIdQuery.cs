using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Roles.Queries
{
    public class GetRoleByExtIdQuery : IRequest<ResponseEntity<Role>>
    {
        public Guid ExtId { get; set; }
    }
}
