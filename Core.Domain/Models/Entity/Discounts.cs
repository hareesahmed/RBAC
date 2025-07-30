using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class Discounts:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
        public string Group { get; set; }
        public string Company { get; set; }
        public decimal Cash { get; set; } = 0.00m;
        public decimal CreditDiscountPercent { get; set; } = 0.00m; 
        public decimal LessByPercent { get; set; } = 0.00m;      
        public decimal RsQty { get; set; } = 0.00m;                
        public decimal DiscountAmount { get; set; } = 0.00m;
        public decimal CashDiscountPercent { get; set; } = 0.00m;   
        public string DiscountSelection { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
      
    }

}
