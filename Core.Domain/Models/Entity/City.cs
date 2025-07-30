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
    public class City:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public int CustomerId { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string AdditionalCity1 { get; set; }
        public string AdditionalCity2 { get; set; }
        public bool IsActive { get; set; }
    }
}
