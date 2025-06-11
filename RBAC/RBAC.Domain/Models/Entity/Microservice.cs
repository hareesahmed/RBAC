using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Microservice
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? BaseUrl { get; set; }
        public string? Version { get; set; }
        public bool IsActive { get; set; } = true;
        public string? HealthCheckEndpoint { get; set; }
        public string? DocumentationUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public List<Resource> Resources { get; set; } = new();
    }
}
