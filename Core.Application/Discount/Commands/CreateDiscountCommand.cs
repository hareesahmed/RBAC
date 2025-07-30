using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Discount.Commands
{
    public class CreateDiscountCommand : IRequest<ResponseEntity<int>>
    {
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
        public string Group { get; set; }
        public string Company { get; set; }
        public decimal Cash { get; set; }
        public decimal CreditDiscountPercent { get; set; }
        public decimal LessByPercent { get; set; }
        public decimal RsQty { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal CashDiscountPercent { get; set; }
        public string DiscountSelection { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
