using Core.Domain.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain.Models.Entity
{
    public class Country:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid? ExtId { get; set; }
        public int CountryId { get; set; }
        public string DialingCode { get; set; }
        public string CurrencyCode { get; set; }
        public bool IsActive { get; set; } = true;
        public string TimezoneRegion { get; set; }
        public string LocaleCode { get; set; }
    }
}
