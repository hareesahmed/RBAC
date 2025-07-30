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
    public class Contacts:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string ContactName { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public long? CrNumber { get; set; }
        public string Type { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
