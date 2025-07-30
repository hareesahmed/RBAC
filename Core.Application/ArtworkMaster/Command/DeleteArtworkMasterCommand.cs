using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.ArtworkMaster.Command
{
    public class DeleteArtworkMasterCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
