using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Years.Command
{
    public class CreateYearCommand : IRequest<ResponseEntity<Guid>>
    {
        public short YearNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string YearType { get; set; }
        public string Status { get; set; }
        public bool IsCurrentYear { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public int ScreenId { get; set; }
    }
}
