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
            var result = await _screenActionRepository.DeleteScreenActionsByExtIdAsync(request.ExtId);

            if (!result)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = "Screen action not found or already deleted.",
                    StatusCode = StatusCodes.Status404NotFound
                };
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                Message = "Screen action deleted successfully.",
                StatusCode = StatusCodes.Status200OK
            };
        }
    }
}
