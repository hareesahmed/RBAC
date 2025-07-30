using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Vendor.Commands
{
    public class PatchVendorCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public VendorDto Vendor { get; set; }
    }

}
