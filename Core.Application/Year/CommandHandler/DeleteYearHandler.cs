using Core.Application.Years.Command;
using Core.Domain.Models.Common;
using Core.Infrastructure.IRepository.Years;
using MediatR;

namespace Core.Application.Years.CommandHandler
{
    public class DeleteYearHandler : IRequestHandler<DeleteYearCommand, ResponseEntity<bool>>
    {
        private readonly IYearRepository _repository;
        public DeleteYearHandler(IYearRepository repository) => _repository = repository;

        public async Task<ResponseEntity<bool>> Handle(DeleteYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var success = await _repository.DeleteYearByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = success,
                    StatusCode = success ? 200 : 404,
                    Success = success,
                    Message = success ? "Year deleted successfully" : "Year not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting Year: {ex.Message}"
                };
            }
        }
    }
}
