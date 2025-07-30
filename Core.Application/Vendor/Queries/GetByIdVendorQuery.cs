using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Vendor.Queries
{
    public class GetByIdVendorQuery:IRequest<ResponseEntity<Vendors>>
    {
        public Guid ExtId { get; set; }
    }
}
