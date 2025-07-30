using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.PriceType.Commands
{
    public class CreatePriceTypeCommand : IRequest<ResponseEntity<int>>
    {
        public string ProductOrItem { get; set; }
        public string Description { get; set; }
        public string UoM { get; set; }
        public decimal GeneralPrice { get; set; }
        public decimal CustomerPrice { get; set; }
        public decimal LocationPrice { get; set; }
        public decimal VAT { get; set; }
        public bool IsActive { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }

}
