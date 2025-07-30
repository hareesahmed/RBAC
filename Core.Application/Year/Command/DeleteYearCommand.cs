using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Years.Command
{
    public class DeleteYearCommand : IRequest<ResponseEntity<bool>>
    {
        public Guid ExtId { get; set; }
    }
}
