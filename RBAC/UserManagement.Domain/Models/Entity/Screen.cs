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
        [Required(ErrorMessage = "MicroserviceId is required.")]
        public int MicroserviceId { get; set; }

        [Required(ErrorMessage = "Screen Name is required.")]
        [StringLength(100, ErrorMessage = "Screen Name cannot exceed 100 characters.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Screen Code is required.")]
        [StringLength(100, ErrorMessage = "Screen Code cannot exceed 100 characters.")]
        public required string Code { get; set; }

        [Required(ErrorMessage = "Display Name is required.")]
        [StringLength(150, ErrorMessage = "Display Name cannot exceed 150 characters.")]
        public required string DisplayName { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Screen Type is required.")]
        [StringLength(50, ErrorMessage = "Screen Type cannot exceed 50 characters.")]
        public string ScreenType { get; set; } = "page";

        [StringLength(500, ErrorMessage = "Route Path cannot exceed 500 characters.")]
        public string? RoutePath { get; set; }

        public int? ParentScreenId { get; set; }

        [StringLength(100, ErrorMessage = "Icon cannot exceed 100 characters.")]
        public string? Icon { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "SortOrder must be a positive number.")]
        public int SortOrder { get; set; } = 0;

        public bool IsMenuItem { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public string? Metadata { get; set; } = "{}";

        [JsonIgnore]
        public List<Microservice> Microservices { get; set; } = new();
    }
}


