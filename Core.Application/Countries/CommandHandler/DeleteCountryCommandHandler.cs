using Core.Application.Countries.Command;
using Core.Domain.IRepository.Countries;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Countries.CommandHandler
{
    public class DeleteCountryCommandHandler : IRequestHandler<DeleteCountryCommand, ResponseEntity<bool>>
    {
        private readonly ICountryRepository _countryRepository;
        public DeleteCountryCommandHandler(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteCountryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _countryRepository.DeleteCountryByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "Country deleted successfully" : "Country not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting Country: {ex.Message}"
                };
            }
        }
    }
}
