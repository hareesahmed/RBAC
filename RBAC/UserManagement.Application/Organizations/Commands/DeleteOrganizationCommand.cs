using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Commands
{
    public class DeleteOrganizationCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }

        public DeleteOrganizationCommand(Guid extId)
        {
            ExtId = extId;
        }
    }
}
