using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.ResponseEntity
{
    public class ArtworkMasterResponse
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public List<ArtworkDetail>? ArtworkDetails { get; set; }
    }
    public class ArtworkDetail
    {
        public Guid ExtId { get; set; }
        public int ArtworkMasterId { get; set; }
        public string Remarks { get; set; }
    }
}
