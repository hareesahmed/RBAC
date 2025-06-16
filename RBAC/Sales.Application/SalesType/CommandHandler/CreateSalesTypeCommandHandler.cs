using MediatR;
using Sales.Application.SalesType.Command;
using Sales.Domain.IRepository.SalesType;
using Sales.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.CommandHandler
{
    public class CreateSalesTypeCommandHandler : IRequestHandler<CreateSalesTypeCommand, ResponseEntity<int>>
    {
        private readonly ISalesTypeRepository _repository;

        public CreateSalesTypeCommandHandler(ISalesTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<int>> Handle(CreateSalesTypeCommand request, CancellationToken cancellationToken)
         {
            try
            {
                var entity = new SalesTypes
                {
                    SalesTypeName = request.SalesTypeName,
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
                    Message = "Sales type created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<int>
                {
                    Result = 0,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}
