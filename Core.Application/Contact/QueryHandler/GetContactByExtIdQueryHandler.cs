using Core.Application.Contact.Queries;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Contact.QueryHandler
{
    public class GetContactByExtIdQueryHandler : IRequestHandler<GetContactByExtIdQuery, ResponseEntity<Contacts>>
    {
        private readonly IContactRepository _contactRepository;

        public GetContactByExtIdQueryHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task<ResponseEntity<Contacts>> Handle(GetContactByExtIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var contactEntity = await _contactRepository.GetContactByExtIdAsync(request.extId);
                return new ResponseEntity<Contacts>
                {
                    Result = contactEntity,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Contacts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Contacts>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving Contacts: {ex.Message}"
                };
            }
        }
    }
}
