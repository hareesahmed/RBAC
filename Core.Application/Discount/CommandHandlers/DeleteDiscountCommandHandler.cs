using Core.Application.Discount.Commands;
using Core.Domain.IRepository.Discount;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Discount.CommandHandlers
{
    public class DeleteDiscountCommandHandler : IRequestHandler<DeleteDiscountCommand, ResponseEntity<bool>>
    {
        private readonly IDiscountRepository _discountRepository;
        public DeleteDiscountCommandHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _discountRepository.DeleteDiscountByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Discount deleted successfully." : "Discount not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting discount: {ex.Message}"
                };
            }
        }
    }
}
