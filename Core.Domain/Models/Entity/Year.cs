using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Core.Domain.Models.Common;

namespace Core.Domain.Models.Entity
{
    public class Year:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public short YearNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string YearType { get; set; }
        public string Status { get; set; }
        public bool IsCurrentYear { get; set; }
        public bool IsActive { get; set; }
    }
}
