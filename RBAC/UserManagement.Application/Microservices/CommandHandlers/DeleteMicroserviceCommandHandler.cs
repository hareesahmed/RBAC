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
    public class DeleteMicroserviceCommandHandler : IRequestHandler<DeleteMicroserviceCommand, bool>
    {
        private readonly IMicroserviceRepository _repository;

        public DeleteMicroserviceCommandHandler(IMicroserviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteMicroserviceCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteMicroserviceAsync(request.ExtId);
        }
    }

}
