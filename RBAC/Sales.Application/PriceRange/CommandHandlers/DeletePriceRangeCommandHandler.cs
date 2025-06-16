using MediatR;
using Sales.Application.PriceRange.Command;
using Sales.Domain.IRepository.PriceRange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace Sales.Application.PriceRange.CommandHandlers
{
    public class DeletePriceRangeCommandHandler : IRequestHandler<DeletePriceRangeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceRangeRepository _repository;

        public DeletePriceRangeCommandHandler(IPriceRangeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeletePriceRangeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteAsync(request.Id);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Price range deleted successfully" : "Price range not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting price range: {ex.Message}"
                };
            }
        }
    }
}
