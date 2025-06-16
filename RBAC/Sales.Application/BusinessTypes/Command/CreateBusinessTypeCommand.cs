using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.Command
{
    public class CreateBusinessTypeCommand : IRequest<ResponseEntity<int>>
    {
        public string BusinessTypeName { get; set; }
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public string HostName { get; set; }
        public string UpdatedBy { get; set; }
    }
}
