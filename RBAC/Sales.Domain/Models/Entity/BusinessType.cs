using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.Models.Entity
{
    public class BusinessType
    {
        public int BusinessTypeId { get; set; }
        public string BusinessTypeName { get; set; }
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public string HostName { get; set; }
        public string UpdatedBy { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
