using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.IRepository.Microservices;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Microservices.QueryHandlers
{
    public class GetMicroserviceByIdQueryHandler : IRequestHandler<GetMicroserviceByIdQuery, ResponseEntity<Microservice?>>
    {
        private readonly IMicroserviceRepository _repository;

        public GetMicroserviceByIdQueryHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Microservice?>> Handle(GetMicroserviceByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<Microservice?>();
            try
            {
                var result = await _repository.GetByIdMicroserviceAsync(request.ExtId);

                response.Result = result;
                response.Success = result != null;
                response.StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound;
                response.Message = result != null ? "Microservice retrieved successfully." : "Microservice not found.";
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error occurred: {ex.Message}";
            }
            return response;
        }
    }
}
