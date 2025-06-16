using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Resource
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Microservice ID is required")]
        public Guid MicroserviceId { get; set; }

        [Required]
        public Guid ScreenId { get; set; }

        [Required(ErrorMessage = "Resource name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Resource name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Resource code is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Resource code must be between 2 and 100 characters")]
        [RegularExpression(@"^[A-Z0-9._]+$", ErrorMessage = "Resource code must contain only uppercase letters, numbers, dots, and underscores")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Resource type is required")]
        [StringLength(50, ErrorMessage = "Resource type cannot exceed 50 characters")]
        [RegularExpression(@"^(API|PAGE|COMPONENT|FEATURE|SERVICE)$", ErrorMessage = "Resource type must be API, PAGE, COMPONENT, FEATURE, or SERVICE")]
        public string ResourceType { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Resource path cannot exceed 500 characters")]
        public string? ResourcePath { get; set; }

        [StringLength(10, ErrorMessage = "HTTP method cannot exceed 10 characters")]
        [RegularExpression(@"^(GET|POST|PUT|DELETE|PATCH|HEAD|OPTIONS)$", ErrorMessage = "Invalid HTTP method")]
        public string? HttpMethod { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsProtected { get; set; } = true;

        public Guid? ParentResourceId { get; set; }

        [Required]
        public string Metadata { get; set; } = "{}";

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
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
