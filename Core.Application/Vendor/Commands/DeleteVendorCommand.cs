using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Vendor.Commands
{
    public class DeleteVendorCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }

}
