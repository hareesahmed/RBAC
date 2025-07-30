using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class UpdateMicroserviceCommandHandler : IRequestHandler<UpdateMicroserviceCommand, bool>
    {
        private readonly IMicroserviceRepository _repository;

        public UpdateMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateMicroserviceCommand request, CancellationToken cancellationToken)
        {
            var microservice = await _repository.GetByIdMicroserviceAsync(request.ExtId);
            if (microservice == null)
                return false;

            microservice.Name = request.Name;
            microservice.Code = request.Code;
            microservice.Description = request.Description;
            microservice.BaseUrl = request.BaseUrl;
            microservice.Version = request.Version;
            microservice.IsActive = request.IsActive;
            microservice.HealthCheckEndpoint = request.HealthCheckEndpoint;
            microservice.DocumentationUrl = request.DocumentationUrl;
            microservice.UpdatedAt = DateTime.UtcNow;

            return await _repository.UpdateMicroserviceAsync(microservice);
        }
    }

}
