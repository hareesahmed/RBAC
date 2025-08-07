using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.ScreenActions.Queries;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.QueryHandlers
{
    public class GetAllScreenQueryHandler : IRequestHandler<GetAllScreenQuery, ResponseEntity<IEnumerable<Screen>>>
    {
        private readonly IScreenRepository _screenRepository;
        public GetAllScreenQueryHandler(IScreenRepository screenRepository) => _screenRepository = screenRepository;

        public async Task<ResponseEntity<IEnumerable<Screen>>> Handle(GetAllScreenQuery request, CancellationToken cancellationToken) 
        {
            try
            {
                var result = await _screenRepository.GetAllScreensAsync();
                return new ResponseEntity<IEnumerable<Screen>>
                {
                    Result = result,
                    Success = true,
                    Message = "Screen retrieved successfully.",
                    StatusCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<Screen>>
                {
                    Result = null,
                    Success = false,
                    Message = $"Error retrieving screen: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }

}
