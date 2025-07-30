using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Customer.Commands
{
    public class CreateCustomerCommand : IRequest<ResponseEntity<int>>
    {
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
        public int? ScreenId { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }

}
