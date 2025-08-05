using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Organizations.Queries
{
    public class GetOrganizationByIdQuery : IRequest<ResponseEntity<Organization?>>
    {
        public Guid ExtId { get; set; }
    }

}
