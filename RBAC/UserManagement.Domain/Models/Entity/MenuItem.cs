using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace UserManagement.Domain.Models.Entity
{
    public class MenuItem : AuditableEntity
    {
        [Required]
        public  int MenuId { get; set; }

        [JsonIgnore]
        public int? ParentItemId { get; set; }

        [Required]
        [StringLength(100)] 
        public required string Title { get; set; } 

        [StringLength(100)]
        public string? Icon { get; set; }

        [Range(0, int.MaxValue)]
        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; }

        public bool IsSeparator { get; set; }

        [Url]
        [StringLength(500)]
        public string? ExternalUrl { get; set; }

        [StringLength(20)]
        public string? BadgeText { get; set; }
        public string Metadata { get; set; } = "{}";
    }   
}
