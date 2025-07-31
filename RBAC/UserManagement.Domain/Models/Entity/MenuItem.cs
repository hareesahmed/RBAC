using System.Text.Json.Serialization;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Domain.Models.Entity
{
    public class MenuItem:AuditFields
    {
        public int Id { get; set; }
        public Guid Ext_Id { get; set; }
        public int menu_id { get; set; }
        [JsonIgnore]
        public int? ParentItemId { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsSeparator { get; set; }
        public string ExternalUrl { get; set; }
        public string BadgeText { get; set; }
        public string Metadata { get; set; } 
    }
}
