using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Microservices.Queries;
using UserManagement.Domain.IRepository.Microservices;

namespace UserManagement.Application.Microservices.QueryHandlers
{
    public class GetAllMicroservicesQueryHandler : IRequestHandler<GetAllMicroservicesQuery, List<Microservice>>
    {
        private readonly IMicroserviceRepository _repository;

        public GetAllMicroservicesQueryHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Microservice>> Handle(GetAllMicroservicesQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllMicroserviceAsync();
        }
    }

}
