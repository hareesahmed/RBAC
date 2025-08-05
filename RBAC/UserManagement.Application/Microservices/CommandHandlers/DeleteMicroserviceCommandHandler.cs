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
    public class DeleteMicroserviceCommandHandler : IRequestHandler<DeleteMicroserviceCommand, ResponseEntity<bool>>
    {
        private readonly IMicroserviceRepository _repository;

        public DeleteMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteMicroserviceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteMicroserviceAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    StatusCode = result ? 200 : 404,
                    Message = result ? "Microservice deleted successfully." : "Microservice not found or already deleted."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = 500,
                    Message = $"An error occurred while deleting the microservice: {ex.Message}"
                };
            }
        }
    }
}
