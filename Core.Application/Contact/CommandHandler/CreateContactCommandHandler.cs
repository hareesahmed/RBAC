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
