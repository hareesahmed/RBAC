using Core.Application.Contact.Queries;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Contact.QueryHandler
{
    public class GetAllContactQueryHandler : IRequestHandler<GetAllContactQuery, ResponseEntity<IEnumerable<Contacts>>>
    {
        private readonly IContactRepository _contactRepository;

        public GetAllContactQueryHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task<ResponseEntity<IEnumerable<Contacts>>> Handle(GetAllContactQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var contactEntity = await _contactRepository.GetAllContactAsync();

                return new ResponseEntity<IEnumerable<Contacts>>
                {
                    Result = contactEntity,
                    StatusCode = StatusCodes.Status200OK,
                    Success = true,
                    Message = "Contacts retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Contacts>>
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
