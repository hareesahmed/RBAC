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
    public class CreateVendorCommand : VendorDto, IRequest<ResponseEntity<Guid>>
    {
    }
}
