using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using Core.Domain.Models.ResponseEntity;
using MediatR;

namespace Core.Application.ArtworkMaster.Queries
{
    public record GetArtworkMasterByExtIdQuery(Guid ExtId) : IRequest<ResponseEntity<ArtworkMasterResponse>>;
}
