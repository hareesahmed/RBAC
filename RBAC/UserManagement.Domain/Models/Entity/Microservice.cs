using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Microservice
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Microservice name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Microservice name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Microservice code is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Microservice code must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Microservice code must contain only uppercase letters, numbers, and underscores")]
        public string Code { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Url(ErrorMessage = "Invalid base URL format")]
        [StringLength(500, ErrorMessage = "Base URL cannot exceed 500 characters")]
        public string? BaseUrl { get; set; }

        [StringLength(20, ErrorMessage = "Version cannot exceed 20 characters")]
        [RegularExpression(@"^v?\d+\.\d+\.\d+(-[a-zA-Z0-9]+)*$", ErrorMessage = "Version must follow semantic versioning format (e.g., v1.0.0 or 1.0.0)")]
        public string? Version { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(500, ErrorMessage = "Health check endpoint cannot exceed 500 characters")]
        public string? HealthCheckEndpoint { get; set; }

        [Url(ErrorMessage = "Invalid documentation URL format")]
        [StringLength(500, ErrorMessage = "Documentation URL cannot exceed 500 characters")]
        public string? DocumentationUrl { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public List<Resource> Resources { get; set; } = new();
    }
}
