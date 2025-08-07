using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.ScreenActions.CommandHandlers
{
    public class DeleteScreenActionCommandHandler : IRequestHandler<DeleteScreenActionCommand, ResponseEntity<bool>>
    {
        private readonly IScreenActionRepository _screenActionRepository;

        public DeleteScreenActionCommandHandler(IScreenActionRepository screenActionRepository)
        {
            _screenActionRepository = screenActionRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteScreenActionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _screenActionRepository.DeleteScreenActionsByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Screen action deleted successfully." : "Screen action not found or already deleted.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error deleting screen action: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
