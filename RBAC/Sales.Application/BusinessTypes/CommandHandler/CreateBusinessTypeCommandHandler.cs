using MediatR;
using Sales.Application.BusinessTypes.Command;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.CommandHandler
{
    public class CreateBusinessTypeCommandHandler : IRequestHandler<CreateBusinessTypeCommand, ResponseEntity<int>>
    {
        private readonly IBusinessTypeRepository _repository;

        public CreateBusinessTypeCommandHandler(IBusinessTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateBusinessTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new BusinessType
                {
                    BusinessTypeName = request.BusinessTypeName,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    CreationDate = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var id = await _repository.CreateAsync(entity);

                return new ResponseEntity<int>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Business type created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating business type: {ex.Message}"
                };
            }
        }
    }
}

