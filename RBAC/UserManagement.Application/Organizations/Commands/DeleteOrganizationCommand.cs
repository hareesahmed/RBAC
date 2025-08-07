using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Commands
{
    public class DeleteOrganizationCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }

        public DeleteOrganizationCommand(Guid extId)
        {
            ExtId = extId;
        }
    }
}
