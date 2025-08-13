using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Infrastructure.IRepository.Years;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Years.CommandHandler
{
    public class DeleteYearCommandHandler : IRequestHandler<DeleteYearCommand, ResponseEntity<bool>>
    {
        private readonly IYearRepository _yearRepository;
        public DeleteYearCommandHandler(IYearRepository yearRepository) => _yearRepository = yearRepository;

        public async Task<ResponseEntity<bool>> Handle(DeleteYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var deleteYear = await _yearRepository.DeleteYearByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = deleteYear,
                    StatusCode = deleteYear ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = deleteYear,
                    Message = deleteYear ? "Year deleted successfully" : "Year not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Year: {ex.Message}"
                };
            }
        }
    }
}
