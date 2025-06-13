using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
        public class Organization
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
            public string? Domain { get; set; }
            public string Status { get; set; } = "active";
            public string? SubscriptionPlan { get; set; }
            public int MaxUsers { get; set; } = 100;
            public string Settings { get; set; } = "{}";
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public Guid? CreatedBy { get; set; }
            public Guid? UpdatedBy { get; set; }
            public bool IsDeleted { get; set; }
            public DateTime DeletedAt { get; set; }
        }    
   
}
