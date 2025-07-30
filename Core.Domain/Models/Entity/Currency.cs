using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Domain.Models.Entity
{
    public class Currency:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public string? CurrencySymbol { get; set; }
        public bool IsActive { get; set; }
        public decimal ExchangeRateToBase { get; set; } = 1.00000000M;
    }
}
