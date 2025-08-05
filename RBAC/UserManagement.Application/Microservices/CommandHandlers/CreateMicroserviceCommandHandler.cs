using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Threading;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class CreateMicroserviceCommandHandler : IRequestHandler<CreateMicroserviceCommand, ResponseEntity<Guid>>
    {
        private readonly IMicroserviceRepository _repository;

        public CreateMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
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
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _repository.AddMicroserviceAsync(microservice);

                return new ResponseEntity<Guid>
                {
                    Result = microservice.ExtId,
                    StatusCode = 201,
                    Success = true,
                    Message = "Microservice created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating microservice: {ex.Message}"
                };
            }
        }
    }
}
