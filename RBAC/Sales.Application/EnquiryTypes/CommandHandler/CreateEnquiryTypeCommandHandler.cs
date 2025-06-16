using Dapper;
using MediatR;
using Sales.Application.EnquiryTypes.Command;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.EnquiryTypes.CommandHandler
{
    public class CreateEnquiryTypeCommandHandler : IRequestHandler<CreateEnquiryTypeCommand, ResponseEntity<int>>
    {
        private readonly IEnquiryTypeRepository _repository;

        public CreateEnquiryTypeCommandHandler(IEnquiryTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateEnquiryTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new EnquiryType
                {
                    EnquiryTypeName = request.EnquiryTypeName,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    CreationDate = DateTimeOffset.UtcNow,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var id = await _repository.CreateAsync(entity);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Enquiry type created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Failed to create enquiry type: {ex.Message}"
                };
            }
        }
    }
}
