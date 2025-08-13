using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Customer.Queries
{
    public record GetAllCustomersQuery : IRequest<ResponseEntity<IEnumerable<Customers>>>
    {
    }
}
