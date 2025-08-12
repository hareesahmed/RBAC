using Core.Application.PriceType.Commands;
using Core.Domain.IRepository.PriceType;
using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.PriceType.CommandHandlers
{
    public class DeletePriceTypeCommandHandler : IRequestHandler<DeletePriceTypeCommand, ResponseEntity<bool>>
    {
        private readonly IPriceTypeRepository _repository;

        public DeletePriceTypeCommandHandler(IPriceTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeletePriceTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeletePriceTypeByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Price type deleted successfully." : "Price type not found."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting price type: {ex.Message}"
                };
            }
        }
    }
}
