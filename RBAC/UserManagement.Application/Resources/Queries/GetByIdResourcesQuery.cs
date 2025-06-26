using MediatR;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Resources.Queries
{
    public record GetByIdResourcesQuery:IRequest<Resource?>
    {
        public Guid ExtId { get; set; }
    }
}
