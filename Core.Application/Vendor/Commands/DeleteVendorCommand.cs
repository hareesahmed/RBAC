using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Vendor.Commands
{
    public class DeleteVendorCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }

}
