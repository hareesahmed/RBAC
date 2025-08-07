using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.QueryHandlers
{
    public class GetAllMicroservicesQueryHandler : IRequestHandler<GetAllMicroservicesQuery, ResponseEntity<List<Microservice>>>
    {
        private readonly IMicroserviceRepository _microserviceRepository;

        public GetAllMicroservicesQueryHandler(IMicroserviceRepository microserviceRepository)
        {
            _microserviceRepository = microserviceRepository;
        }

        public async Task<ResponseEntity<List<Microservice>>> Handle(GetAllMicroservicesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var microservicesResponse = await _microserviceRepository.GetAllMicroserviceAsync();

                if (microservicesResponse == null || microservicesResponse.Count == 0)
                {
                    return new ResponseEntity<List<Microservice>>
                    {
                        Result = null,
                        Success = false,
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "No microservices found."
                    };
                }

                return new ResponseEntity<List<Microservice>>
                {
                    Result = microservicesResponse,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Microservices retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<List<Microservice>>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving microservices: {ex.Message}"
                };
            }
        }
    }
}
