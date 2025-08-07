using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Screen: AuditableEntity
    {
        public int MicroserviceId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string? Description { get; set; }
        public string ScreenType { get; set; } = "page";
        public string? RoutePath { get; set; }
        public int? ParentScreenId { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsMenuItem { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public string Metadata { get; set; } = "{}";          
        [JsonIgnore]
        public List<Microservice> Microservices { get; set; }
    }
}


