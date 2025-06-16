using MediatR;
using Sales.Application.EnquiryTypes.Command;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.CommandHandler
{
    public class UpdateEnquiryTypeCommandHandler : IRequestHandler<UpdateEnquiryTypeCommand, ResponseEntity<bool>>
    {
        private readonly IEnquiryTypeRepository _repository;

        public UpdateEnquiryTypeCommandHandler(IEnquiryTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateEnquiryTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new EnquiryType
                {
                    EnquiryTypeId = request.EnquiryTypeId,
                    EnquiryTypeName = request.EnquiryTypeName,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var updated = await _repository.UpdateAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = updated,
                    StatusCode = updated ? 200 : 404,
                    Success = updated,
                    Message = updated ? "Enquiry type updated successfully" : "Enquiry type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating enquiry type: {ex.Message}"
                };
            }
        }
    }
}
