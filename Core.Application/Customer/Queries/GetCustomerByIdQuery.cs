using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Customer.Queries
{
    public record GetCustomerByIdQuery : IRequest<ResponseEntity<Customers>>
    {
        public Guid ExtId { get; set; }

        public GetCustomerByIdQuery(Guid extId)
        {
            ExtId = extId;
        }
    }
}
