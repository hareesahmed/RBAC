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
        public Guid ExtId { get; set; }
        public int? MenuId { get; set; }

        [JsonIgnore]
        public int? ParentItemId { get; set; }
        public required string Title { get; set; }
        public string? Icon { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsActive { get; set; }
        public bool IsSeparator { get; set; }
        public string? ExternalUrl { get; set; }
        public string? BadgeText { get; set; }
        public string Metadata { get; set; } = "{}";

    }   
}
