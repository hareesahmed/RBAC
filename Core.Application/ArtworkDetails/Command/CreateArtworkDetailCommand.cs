using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkDetail.Command
{
    public class CreateArtworkDetailCommand : IRequest<ResponseEntity<Guid>>
    {
        public int ArtworkMasterId { get; set; }
        public string Remarks { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
