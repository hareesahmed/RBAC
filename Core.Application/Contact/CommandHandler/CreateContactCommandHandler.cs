using Core.Application.BusinessTypes.Command;
using Core.Application.Contact.Command;
using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Common;
using Core.Domain.Models.Entity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.CommandHandler
{
    public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, ResponseEntity<Guid>>
    {
        private readonly IContactRepository _repository;
        public CreateContactCommandHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<Guid>> Handle(CreateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Contacts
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
                    CreatedAt = request.CreatedAt,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = request.UpdatedAt,
                    IsActive=true
                };
                var id = await _repository.CreateAsync(entity);

                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Contacts created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating Contacts: {ex.Message}"
                };
            }
        }
    }
}
