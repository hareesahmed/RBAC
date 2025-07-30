using Core.Domain.Models.Common;

namespace Core.Domain.Models.Entity
{
    public class ArtworkDetails:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public int ArtworkMasterId { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
    }
}
