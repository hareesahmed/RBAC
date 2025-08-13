using Core.Application.PriceType.Commands;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.PriceType.CommandHandlers
{
    public class DeletePriceTypeCommandHandler : IRequestHandler<DeletePriceTypeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceTypeRepository _priceTypeRepository;
        public DeletePriceTypeCommandHandler(IPriceTypeRepository priceTypeRepository)
        {
            _priceTypeRepository = priceTypeRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeletePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var deletePriceType = await _priceTypeRepository.DeletePriceTypeByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = deletePriceType,
                    StatusCode = deletePriceType ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = deletePriceType,
                    Message = deletePriceType ? "Price type deleted successfully." : "Price type not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting price type: {ex.Message}"
                };
            }
        }
    }
}
