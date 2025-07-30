using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Countries.Command
{
    public class CreateCountryCommand : IRequest<ResponseEntity<Guid>>
    {
        public Guid? ExtId { get; set; } = Guid.NewGuid();
        public int CountryId { get; set; }
        public string DialingCode { get; set; }
        public string CurrencyCode { get; set; }
        public bool IsActive { get; set; } = true;
        public string TimezoneRegion { get; set; }
        public string LocaleCode { get; set; }
        public int ScreenId { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
