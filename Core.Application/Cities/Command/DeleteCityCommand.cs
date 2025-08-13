using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Cities.Command
{
    public class DeleteCityCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
