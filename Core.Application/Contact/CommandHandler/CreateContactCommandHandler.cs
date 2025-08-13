using Core.Application.Contact.Command;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Contact.CommandHandler
{
    public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, ResponseEntity<Guid>>
    {
        private readonly IContactRepository _contactRepository;
        public CreateContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task<ResponseEntity<Guid>> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var contactEntity = new Contacts
                {
                    ExtId = Guid.NewGuid(), 
                    ContactName = request.ContactName,
                    Title = request.Title,
                    Company = request.Company,
                    CrNumber = request.CrNumber,
                    Type = request.Type,
                    Email = request.Email,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    IsActive = true
                };
                var response = await _contactRepository.CreateContactAsync(contactEntity);

                return new ResponseEntity<Guid>
                {
                    Result = response,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Contacts created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating Contacts: {ex.Message}"
                };
            }
        }
    }
}
