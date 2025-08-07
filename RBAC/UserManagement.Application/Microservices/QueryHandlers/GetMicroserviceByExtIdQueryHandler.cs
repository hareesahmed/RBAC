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
            try
            {
                var response = await _microserviceRepository.GetMicroserviceByExtIdAsync(request.ExtId);
                return new ResponseEntity<Microservice?>
                {
                    Result = response,
                    Success = response != null,
                    StatusCode = response != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = response != null ? "Microservice retrieved successfully." : "Microservice not found."
                }; 
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Microservice?>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error occurred: {ex.Message}"
                };
            }
        }
    }
}
