using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.Command
{
    public class UpdateSalesTypeCommand : IRequest<ResponseEntity<bool>>
    {
        public int SalesTypeId { get; set; }
        public string SalesTypeName { get; set; }
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public string HostName { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
