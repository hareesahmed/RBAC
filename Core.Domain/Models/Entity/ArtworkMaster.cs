using Core.Domain.Models.Common;
using System.Text.Json.Serialization;

namespace Core.Domain.Models.Entity
{
    public class ArtworkMasters:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public List<ArtworkDetails> ArtworkDetails { get; set; } = new();
    }
}
