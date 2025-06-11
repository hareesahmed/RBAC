using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Microservices.Commands
{
    public class DeleteMicroserviceCommand : IRequest<bool>
    {
        public Guid Id { get; }

        public DeleteMicroserviceCommand(Guid id)
        {
            Id = id;
        }
    }

}
