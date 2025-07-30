using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.ArtworkDetail.Command
{
    public class DeleteArtworkDetailCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
