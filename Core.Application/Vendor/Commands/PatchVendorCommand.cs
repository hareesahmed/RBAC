using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;

namespace Core.Application.Vendor.Commands
{
    public class PatchVendorCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public VendorDto Vendor { get; set; }
    }

}
