using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.QueryHandlers
{
    public class GetScreenByExtIdQueryHandler : IRequestHandler<GetScreenByExtIdQuery, ResponseEntity<Screen>>
    {
        private readonly IScreenRepository _screenRepository;
        public GetScreenByExtIdQueryHandler(IScreenRepository screenRepository) => _screenRepository = screenRepository;

        public async Task<ResponseEntity<Screen>> Handle(GetScreenByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _screenRepository.GetScreensByExtIdAsync(request.ExtId);
            if (result == null)
            {
                return new ResponseEntity<Screen>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status404NotFound,
                    Success = false,
                    Message = $"Screen with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<Screen>
            {
                Result = result,
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Screen retrieved successfully."
            };
        }
    }

}
