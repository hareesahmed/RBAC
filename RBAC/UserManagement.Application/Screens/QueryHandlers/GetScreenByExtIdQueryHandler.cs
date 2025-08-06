using MediatR;
using System.Security.Authentication.ExtendedProtection;
using UserManagement.Application.RolesPermissions.Queries;
using UserManagement.Application.Screens.Queries;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.QueryHandlers
{
    public class GetScreenByExtIdQueryHandler : IRequestHandler<GetScreenByExtIdQuery, ResponseEntity<Screen>>
    {
        private readonly IScreenRepository _repository;
        public GetScreenByExtIdQueryHandler(IScreenRepository repository) => _repository = repository;

        public async Task<ResponseEntity<Screen>> Handle(GetScreenByExtIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.GetByIdScreensAsync(request.ExtId);
            if (result == null)
            {
                return new ResponseEntity<Screen>
                {
                    Result = null,
                    StatusCode = 404,
                    Success = false,
                    Message = $"Screen with ID '{request.ExtId}' not found."
                };
            }

            return new ResponseEntity<Screen>
            {
                Result = result,
                StatusCode = 200,
                Success = true,
                Message = "Screen retrieved successfully."
            };
        }
    }

}
