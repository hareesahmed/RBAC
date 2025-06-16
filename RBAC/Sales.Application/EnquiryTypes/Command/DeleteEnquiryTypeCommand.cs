using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.Command
{
    public class DeleteEnquiryTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public int Id { get; set; }
    }
}
