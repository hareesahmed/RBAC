using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Vendor.Queries
{
    public class GetVendorByExtIdQuery:IRequest<ResponseEntity<Vendors>>
    {
        public Guid ExtId { get; set; }
    }
}
