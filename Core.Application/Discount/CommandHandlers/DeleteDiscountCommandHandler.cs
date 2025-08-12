using Core.Application.Discount.Commands;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Discount.CommandHandlers
{
    public class DeleteDiscountCommandHandler : IRequestHandler<DeleteDiscountCommand, ResponseEntity<bool>>
    {
        private readonly IDiscountRepository _repository;

        public DeleteDiscountCommandHandler(IDiscountRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteDiscountByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Discount deleted successfully." : "Discount not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting discount: {ex.Message}"
                };
            }
        }
    }
}
