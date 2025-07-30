using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class PriceTypes:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string ProductOrItem { get; set; } 
        public string Description { get; set; }
        public string UoM { get; set; } 
        public decimal GeneralPrice { get; set; } = 0.00m;
        public decimal CustomerPrice { get; set; } = 0.00m;
        public decimal LocationPrice { get; set; } = 0.00m;
        public decimal VAT { get; set; }
        public bool IsActive { get; set; }
      
    }

}
