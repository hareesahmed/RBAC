using MediatR;
using Sales.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.Queries
{
    public record GetSalesTypeByIdQuery(int Id) : IRequest<ResponseEntity<SalesTypes>>;
}
