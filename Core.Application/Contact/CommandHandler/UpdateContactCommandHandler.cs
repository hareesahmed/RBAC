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
                    ContactOwner = request.ContactOwner,
                    LeadSourceId = request.LeadSourceId,
                    CustId = request.CustId,
                    Currency = request.Currency,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    AccountName = request.AccountName,
                    JobTitleId = request.JobTitleId,
                    Email = request.Email,
                    SecondaryEmail = request.SecondaryEmail,
                    VatId = request.VatId,
                    ContactTypeId = request.ContactTypeId,
                    Shareholder = request.Shareholder,
                    DepartmentId = request.DepartmentId,
                    Phone = request.Phone,
                    HomePhone = request.HomePhone,
                    OtherPhone = request.OtherPhone,
                    Fax = request.Fax,
                    Mobile = request.Mobile,
                    AssistantId = request.AssistantId,
                    AssistantPhone = request.AssistantPhone,
                    ReportingTo = request.ReportingTo,
                    SkypeId = request.SkypeId,
                    TwitterId = request.TwitterId,
                    EmployeeAddress = request.EmployeeAddress,
                    CityId = request.CityId,
                    CustomerCompanyId = request.CustomerCompanyId,
                    SourceId = request.SourceId,
                    CountryId = request.CountryId,
                    IsActive = request.IsActive,
                    ScreenId = 1,
                    CreatedBy = 1,
                    UpdatedBy = 1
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
