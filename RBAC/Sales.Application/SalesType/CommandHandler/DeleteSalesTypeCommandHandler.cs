using MediatR;
using Sales.Application.SalesType.Command;
using Sales.Domain.IRepository.SalesType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.SalesType.CommandHandler
{
    public class DeleteSalesTypeCommandHandler : IRequestHandler<DeleteSalesTypeCommand, ResponseEntity<bool>>
    {
        private readonly ISalesTypeRepository _repository;

        public DeleteSalesTypeCommandHandler(ISalesTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteSalesTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.Id);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Sales type deleted successfully" : "Sales type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting sales type: {ex.Message}"
                };
            }
        }
    }
}
