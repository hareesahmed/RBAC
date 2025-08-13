using Core.Application.Contact.Command;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Contact.CommandHandler
{
    public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand, ResponseEntity<bool>>
    {
        private readonly IContactRepository _contactRepository;

        public UpdateContactCommandHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var contactsEntity = new Contacts
                {
                    ExtId = request.ExtId,
                    ContactName = request.ContactName,
                    Title = request.Title,
                    Company = request.Company,
                    CrNumber = request.CrNumber,
                    Type = request.Type,
                    Email = request.Email,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.Now,
                    ScreenId = request.ScreenId,
                    CreatedBy = request.CreatedBy,
                    CreatedAt=request.CreatedAt,
                };

                var result = await _contactRepository.UpdateContactByExtIdAsync(contactsEntity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Contacts updated successfully" : "Contacts not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating Contacts: {ex.Message}"
                };
            }
        }
    }
}
