using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();
    }
}
