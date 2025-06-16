using MediatR;
using Sales.Application.SalesType.Command;
using Sales.Domain.IRepository.SalesType;
using Sales.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.CommandHandler
{
    public class UpdateSalesTypeCommandHandler : IRequestHandler<UpdateSalesTypeCommand, ResponseEntity<bool>>
    {
        private readonly ISalesTypeRepository _repository;

        public UpdateSalesTypeCommandHandler(ISalesTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateSalesTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new SalesTypes
                {
                    SalesTypeId = request.SalesTypeId,
                    SalesTypeName = request.SalesTypeName,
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
                    Message = result ? "Sales type updated successfully" : "Sales type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating sales type: {ex.Message}"
                };
            }
        }
    }
}
