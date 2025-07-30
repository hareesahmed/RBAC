using Core.Domain.Models.Common;
using Core.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Core.Application.Vendor.Commands
{
    public class UpdateVendorCommand :VendorDto, IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; } 
    }

}
