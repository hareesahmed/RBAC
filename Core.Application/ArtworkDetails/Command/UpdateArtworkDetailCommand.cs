using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkDetail.Command
{
    public class UpdateArtworkDetailCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public int UpdatedBy { get; set; }
    }
}
