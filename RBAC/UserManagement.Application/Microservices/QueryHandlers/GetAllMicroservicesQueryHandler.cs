using MediatR;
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
    public class GetAllMicroservicesQueryHandler : IRequestHandler<GetAllMicroservicesQuery, ResponseEntity<List<Microservice>>>
    {
        private readonly IMicroserviceRepository _repository;

        public GetAllMicroservicesQueryHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<List<Microservice>>> Handle(GetAllMicroservicesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var microservices = await _repository.GetAllMicroserviceAsync();

                if (microservices == null || microservices.Count == 0)
                {
                    return new ResponseEntity<List<Microservice>>
                    {
                        Result = null,
                        Success = false,
                        StatusCode = 404,
                        Message = "No microservices found."
                    };
                }

                return new ResponseEntity<List<Microservice>>
                {
                    Result = microservices,
                    Success = true,
                    StatusCode = 200,
                    Message = "Microservices retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<List<Microservice>>
                {
                    Result = null,
                    Success = false,
                    StatusCode = 500,
                    Message = $"Error retrieving microservices: {ex.Message}"
                };
            }
        }
    }
}
