using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Domain.Models.Entity
{
    public class SalesTypes
    {
        public int SalesTypeId { get; set; }
        public string SalesTypeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int LoginId { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public string HostName { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
