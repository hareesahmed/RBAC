using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;

namespace Core.Application.Vendor.Commands
{
    public class CreateVendorCommand : VendorDto, IRequest<ResponseEntity<Guid>>
    {
    }
}
