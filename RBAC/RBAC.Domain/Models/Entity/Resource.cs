using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Resource
    {
        public Guid Id { get; set; }
        public Guid MicroserviceId { get; set; }
        public Guid ScreenId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string ResourceType { get; set; } = string.Empty;
        public string? ResourcePath { get; set; }
        public string? HttpMethod { get; set; }
        public string? Description { get; set; }
        public bool IsProtected { get; set; } = true;
        public Guid? ParentResourceId { get; set; }
        public string Metadata { get; set; } = "{}";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DeletedAt { get; set; }

        // Navigation properties
        [JsonIgnore]
        public Screen? Screen { get; set; }
        [JsonIgnore]
        public Microservice? Microservice { get; set; }
        [JsonIgnore]
        public List<Permission> Permissions { get; set; } = new();
    }
}
