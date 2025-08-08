using MediatR;
using UserManagement.Domain.Models.Entity;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class CreateMicroserviceCommandHandler : IRequestHandler<CreateMicroserviceCommand, ResponseEntity<Guid>>
    {
        private readonly IMicroserviceRepository _microserviceRepository;

        public CreateMicroserviceCommandHandler(IMicroserviceRepository microserviceRepository)
        {
            _microserviceRepository = microserviceRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateMicroserviceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var microservice = new Microservice
                {
                    ExtId = Guid.NewGuid(),
                    Name = request.Name,
                    Code = request.Code,
                    Description = request.Description,
                    BaseUrl = request.BaseUrl,
                    Version = request.Version,
                    IsActive = request.IsActive,
                    HealthCheckEndpoint = request.HealthCheckEndpoint,
                    DocumentationUrl = request.DocumentationUrl,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _microserviceRepository.CreateMicroserviceAsync(microservice);

                return new ResponseEntity<Guid>
                {
                    Result = microservice.ExtId,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Microservice created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating microservice: {ex.Message}"
                };
            }
        }
    }
}
