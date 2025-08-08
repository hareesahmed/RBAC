using MediatR;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Resources.Commands
{
    public class DeleteResourcesCommand:IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
