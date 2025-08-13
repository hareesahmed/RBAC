using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Customer.Queries
{
    public record GetCustomerByExtIdQuery : IRequest<ResponseEntity<Customers>>
    {
        public Guid ExtId { get; set; }

        public GetCustomerByExtIdQuery(Guid extId)
        {
            ExtId = extId;
        }
    }
}
