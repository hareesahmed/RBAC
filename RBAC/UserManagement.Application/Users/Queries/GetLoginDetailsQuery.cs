using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Responses;

namespace UserManagement.Application.Users.Queries
{
    public class GetLoginDetailsQuery : IRequest<ResponseEntity<LoginDTO>>
    {
        public Guid UserId { get; set; }

        public GetLoginDetailsQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
