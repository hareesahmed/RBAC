using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.PriceRange.Command
{
    public class CreatePriceRangeCommand : IRequest<ResponseEntity<int>>
    {
        public int CompanyId { get; set; }
        public decimal PriceRangeValue { get; set; }
        public int CurrencyId { get; set; }
        //public DateTimeOffset ValidFrom { get; set; }
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public string HostName { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }
}
