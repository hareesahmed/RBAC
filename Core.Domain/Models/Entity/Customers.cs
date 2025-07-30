using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class Customers:AuditFields
    {
        public int Id { get; set; }
        public Guid? ExtId { get; set; }
        public string? CustomerCode { get; set; }
        public bool CreditControlStatus { get; set; }
        public string ApprovalStatus { get; set; }
        public decimal CreditLimit { get; set; }
        public string CprNumber { get; set; }
        public string SijjilatScreenshotUrl { get; set; }
        public string DefaultAddress { get; set; }
        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }
        public int CityId { get; set; }
        public bool IsActive {  get; set; }
       
    }
}
