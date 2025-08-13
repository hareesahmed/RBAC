using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Countries.Command
{
    public class DeleteCountryCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
