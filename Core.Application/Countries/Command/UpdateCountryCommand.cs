using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Countries.Command
{
    public class UpdateCountryCommand : IRequest<ResponseEntity<bool>>
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public int CountryId { get; set; }
        public string DialingCode { get; set; }
        public string CurrencyCode { get; set; }
        public bool IsActive { get; set; }
        public string TimezoneRegion { get; set; }
        public string LocaleCode { get; set; }
        public int ScreenId { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
