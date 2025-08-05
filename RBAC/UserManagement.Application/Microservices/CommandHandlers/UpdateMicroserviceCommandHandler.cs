using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class UpdateMicroserviceCommandHandler : IRequestHandler<UpdateMicroserviceCommand, ResponseEntity<bool>>
    {
        private readonly IMicroserviceRepository _repository;

        public UpdateMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateMicroserviceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var microservice = await _repository.GetByIdMicroserviceAsync(request.ExtId);

                if (microservice == null)
                {
                    return new ResponseEntity<bool>
                    {
                        Result = false,
                        Success = false,
                        StatusCode = 404,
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

                var updated = await _repository.UpdateMicroserviceAsync(microservice);

                return new ResponseEntity<bool>
                {
                    Result = updated,
                    Success = updated,
                    StatusCode = updated ? 200 : 500,
                    Message = updated ? "Microservice updated successfully." : "Update failed."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = 500,
                    Message = $"Error updating microservice: {ex.Message}"
                };
            }
        }
    }
}
