using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkMaster.Command
{
    public class CreateArtworkMasterCommand : IRequest<ResponseEntity<Guid>>
    {
        public string Remarks { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
