using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.Screens.CommandHandlers
{
    public class DeleteScreenCommandHandler : IRequestHandler<DeleteScreenCommand, ResponseEntity<bool>>
    {
        private readonly IScreenRepository _screenRepository;
        public DeleteScreenCommandHandler(IScreenRepository screenRepository) => _screenRepository = screenRepository;

        public async Task<ResponseEntity<bool>> Handle(DeleteScreenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _screenRepository.DeleteScreensByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Screen deleted successfully." : "Screen not found or already deleted.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error deleting screen: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }

}
