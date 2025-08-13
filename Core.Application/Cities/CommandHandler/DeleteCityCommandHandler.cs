using Core.Application.Cities.Command;
using Core.Domain.IRepository.Cities;
using Core.Domain.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Core.Application.Cities.CommandHandler
{
    public class DeleteCityCommandHandler : IRequestHandler<DeleteCityCommand, ResponseEntity<bool>>
    {
        private readonly ICityRepository _cityRepository;
        public DeleteCityCommandHandler(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }
        public async Task<ResponseEntity<bool>> Handle(DeleteCityCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _cityRepository.DeleteCityByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = result,
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result,
                    Message = result ? "City deleted successfully" : "City not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting City: {ex.Message}"
                };
            }
        }
    }
}
