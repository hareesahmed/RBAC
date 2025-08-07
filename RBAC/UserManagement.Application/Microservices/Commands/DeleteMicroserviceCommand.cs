using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.Commands
{
    public class DeleteMicroserviceCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; }

        public DeleteMicroserviceCommand(Guid extId)
        {
            ExtId = extId;
        }
    }
}
