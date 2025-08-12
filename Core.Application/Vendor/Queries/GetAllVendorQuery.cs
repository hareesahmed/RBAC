using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Vendor.Queries
{
    public class GetAllVendorQuery : IRequest<ResponseEntity<IEnumerable<Vendors>>>
    {
    }
}
