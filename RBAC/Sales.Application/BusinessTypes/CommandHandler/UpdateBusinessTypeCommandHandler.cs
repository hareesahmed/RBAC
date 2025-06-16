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
    public class UpdateBusinessTypeCommandHandler : IRequestHandler<UpdateBusinessTypeCommand, ResponseEntity<bool>>
    {
        private readonly IBusinessTypeRepository _repository;

        public UpdateBusinessTypeCommandHandler(IBusinessTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateBusinessTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new BusinessType
                {
                    BusinessTypeId = request.BusinessTypeId,
                    BusinessTypeName = request.BusinessTypeName,
                    IsActive = request.IsActive,
                    LoginId = request.LoginId,
                    HostName = request.HostName,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                var result = await _repository.UpdateAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Business type updated successfully" : "Business type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating business type: {ex.Message}"
                };
            }
        }
    }
}
