using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;

namespace Core.Application.Contact.Queries
{
    public record GetContactByExtIdQuery(Guid extId) : IRequest<ResponseEntity<Contacts>>;
}
