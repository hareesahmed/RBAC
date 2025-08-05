using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Microservices.Commands
{
    public class DeleteMicroserviceCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; }

        public DeleteMicroserviceCommand(Guid extId)
        {
            ExtId = extId;
        }
    }
}
