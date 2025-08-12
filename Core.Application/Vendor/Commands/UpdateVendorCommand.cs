using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;

namespace Core.Application.Vendor.Commands
{
    public class UpdateVendorCommand :VendorDto, IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; } 
    }

}
