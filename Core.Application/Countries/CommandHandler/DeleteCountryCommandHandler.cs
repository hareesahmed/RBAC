using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using MediatR;

namespace Core.Application.Countries.CommandHandler
{
    public class DeleteCountryCommandHandler : IRequestHandler<DeleteCountryCommand, ResponseEntity<bool>>
    {
        private readonly ICountryRepository _repository;

        public DeleteCountryCommandHandler(ICountryRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteCountryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.DeleteCountryByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? 200 : 404,
                    Success = result,
                    Message = result ? "Country deleted successfully" : "Country not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting Country: {ex.Message}"
                };
            }
        }
    }
}
