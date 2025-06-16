using MediatR;
using Sales.Application.BusinessTypes.Command;
using Sales.Domain.IRepository.BusinessTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.BusinessTypes.CommandHandler
{
    public class DeleteBusinessTypeCommandHandler : IRequestHandler<DeleteBusinessTypeCommand, ResponseEntity<bool>>
    {
        private readonly IBusinessTypeRepository _repository;

        public DeleteBusinessTypeCommandHandler(IBusinessTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteBusinessTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.Id);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Business type deleted successfully" : "Business type not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting business type: {ex.Message}"
                };
            }
        }
    }
}
