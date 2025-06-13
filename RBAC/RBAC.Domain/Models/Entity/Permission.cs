using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace UserManagement.Domain.Models.Entity
{
    public class Permission
    {
        public Guid Id { get; set; }
        public Guid ResourceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsSystemPermission { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DeletedAt { get; set; }
        // Navigation properties
        [JsonIgnore]
        public Screen? Resource { get; set; }
        [JsonIgnore]
        public List<RolePermission> RolePermissions { get; set; } = new();
    }
}
