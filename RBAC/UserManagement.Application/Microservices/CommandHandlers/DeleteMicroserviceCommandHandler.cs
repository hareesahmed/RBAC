using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Microservices.Commands;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.CommandHandlers
{
    public class DeleteMicroserviceCommandHandler : IRequestHandler<DeleteMicroserviceCommand, ResponseEntity<bool>>
    {
        private readonly IMicroserviceRepository _microserviceRepository;

        public DeleteMicroserviceCommandHandler(IMicroserviceRepository microserviceRepository)
        {
            _microserviceRepository = microserviceRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteMicroserviceCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _microserviceRepository.DeleteMicroserviceAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = result ? "Microservice deleted successfully." : "Microservice not found or already deleted."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"An error occurred while deleting the microservice: {ex.Message}"
                };
            }
        }
    }
}
