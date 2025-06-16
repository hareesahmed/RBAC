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
    public class MenuItem
    {
        public Guid Id { get; set; }
        public Guid menu_id { get; set; }
        [JsonIgnore]
        public Guid? ScreenId { get; set; }
        [JsonIgnore]
        public Guid? ParentItemId { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsSeparator { get; set; }
        public string ExternalUrl { get; set; }
        public string BadgeText { get; set; }
        public string Metadata { get; set; } 
        public DateTimeOffset created_at { get; set; }
        public DateTimeOffset updated_at { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTimeOffset? DeletedAt { get; set; }

    }
}
