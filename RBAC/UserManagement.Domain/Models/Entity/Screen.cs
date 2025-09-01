using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Screen: AuditableEntity
    {
        [Required]
        public int MicroserviceId { get; set; }

        [Required]
        [StringLength(100)]
        public  required string Name { get; set; }

        [Required]
        [StringLength(100)]
        public required string Code { get; set; }

        [Required]
        [StringLength(150)]
        public required string DisplayName { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string ScreenType { get; set; } = "page";

        [StringLength(500)]
        public string? RoutePath { get; set; }

        public int? ParentScreenId { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; }

        [Range(0, int.MaxValue)]
        public int SortOrder { get; set; } = 0;

        public bool IsMenuItem { get; set; } = true;

        public bool IsActive { get; set; } = true;

        [Required]
        public string Metadata { get; set; } = "{}";

        [JsonIgnore]
        public List<Microservice> Microservices { get; set; } = new();
    }
}


