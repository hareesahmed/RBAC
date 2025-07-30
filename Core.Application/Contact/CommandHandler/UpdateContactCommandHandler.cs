using Core.Application.BusinessTypes.Command;
using Core.Application.Contact.Command;
using Core.Domain.IRepository.BusinessTypes;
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
    public class UpdateContactCommandHandler : IRequestHandler<UpdateContactCommand, ResponseEntity<bool>>
    {
        private readonly IContactRepository _repository;

        public UpdateContactCommandHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<bool>> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Contacts
                {
                    ExtId=request.ExtId,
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

                var result = await _repository.UpdateAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Contacts updated successfully" : "Contacts not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating Contacts: {ex.Message}"
                };
            }
        }
    }
}
