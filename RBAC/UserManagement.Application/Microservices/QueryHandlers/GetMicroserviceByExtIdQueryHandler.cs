using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.QueryHandlers
{
    public class GetMicroserviceByExtIdQueryHandler : IRequestHandler<GetMicroserviceByExtIdQuery, ResponseEntity<Microservice?>>
    {
        private readonly IMicroserviceRepository _microserviceRepository;

        public GetMicroserviceByExtIdQueryHandler(IMicroserviceRepository microserviceRepository)
        {
            _microserviceRepository = microserviceRepository;
        }

        public async Task<ResponseEntity<Microservice?>> Handle(GetMicroserviceByExtIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _microserviceRepository.GetMicroserviceByExtIdAsync(request.ExtId);

            if (response == null)
            {
                throw new KeyNotFoundException("Microservice not found.");
            }

            return new ResponseEntity<Microservice?>
            {
                Result = response,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Microservice retrieved successfully."
            };
        }
    }
}
