using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Customer.Commands
{
    public class DeleteCustomerCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
