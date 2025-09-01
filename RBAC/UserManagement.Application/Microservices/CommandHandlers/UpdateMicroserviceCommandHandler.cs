using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class UpdateMicroserviceCommandHandler : IRequestHandler<UpdateMicroserviceCommand, ResponseEntity<bool>>
    {
        private readonly IMicroserviceRepository _microserviceRepository;

        public UpdateMicroserviceCommandHandler(IMicroserviceRepository microserviceRepository)
        {
            _microserviceRepository = microserviceRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateMicroserviceCommand request, CancellationToken cancellationToken)
        {
            var microservice = await _microserviceRepository.GetMicroserviceByExtIdAsync(request.ExtId);

            if (microservice == null)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Microservice not found."
                };
            }

            microservice.Name = request.Name;
            microservice.Code = request.Code;
            microservice.Description = request.Description;
            microservice.BaseUrl = request.BaseUrl;
            microservice.Version = request.Version;
            microservice.IsActive = request.IsActive;
            microservice.HealthCheckEndpoint = request.HealthCheckEndpoint;
            microservice.DocumentationUrl = request.DocumentationUrl;
            microservice.UpdatedAt = DateTime.UtcNow;

            var response = await _microserviceRepository.UpdateMicroserviceByExtIdAsync(microservice);

            return new ResponseEntity<bool>
            {
                Result = response,
                Success = response,
                StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError,
                Message = response ? "Microservice updated successfully." : "Update failed."
            };
        }
    }
}
