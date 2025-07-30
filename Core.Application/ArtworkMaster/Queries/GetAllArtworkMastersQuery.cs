using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Domain.Models.ResponseEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.ArtworkMaster.Queries
{
    public record GetAllArtworkMastersQuery : IRequest<ResponseEntity<IEnumerable<ArtworkMasterResponse>>>;
}
