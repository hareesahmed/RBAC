using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class ShipmentModes:AuditFields
    {
        public int ShipmentModeId { get; set; }
        public Guid ExtId { get; set; }
        public string ModeCode { get; set; }
        public string ModeName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
    }

}
