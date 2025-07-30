using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class CreateMicroserviceCommandHandler : IRequestHandler<CreateMicroserviceCommand, Guid>
    {
        private readonly IMicroserviceRepository _repository;

        public CreateMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateMicroserviceCommand request, CancellationToken cancellationToken)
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
            return microservice.ExtId;
        }
    }

}
