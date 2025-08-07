using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.Queries
{
    public record GetMicroserviceByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<Microservice?>>;
}
