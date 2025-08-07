using MediatR;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.Queries
{
    public class GetAllMicroservicesQuery : IRequest<ResponseEntity<List<Microservice>>>{ }
}
