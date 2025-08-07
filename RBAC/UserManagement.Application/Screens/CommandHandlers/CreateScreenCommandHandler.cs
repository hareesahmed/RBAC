using MediatR;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;


namespace UserManagement.Application.Screens.CommandHandlers
{
    public class CreateScreenCommandHandler : IRequestHandler<CreateScreenCommand, ResponseEntity<Guid>>
    {
        private readonly IScreenRepository _screenRepository;
        public CreateScreenCommandHandler(IScreenRepository screenRepository)
        {
            _screenRepository = screenRepository;
        }
        public async Task<ResponseEntity<Guid>> Handle(CreateScreenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var screen = new Screen
                {
                    ExtId = Guid.NewGuid(),
                    MicroserviceId = request.MicroserviceId,
                    Name = request.Name,
                    Code = request.Code,
                    DisplayName = request.DisplayName,
                    Description = request.Description,
                    ScreenType = request.ScreenType,
                    RoutePath = request.RoutePath,
                    ParentScreenId = request.ParentScreenId,
                    Icon = request.Icon,
                    SortOrder = request.SortOrder,
                    IsMenuItem = request.IsMenuItem,
                    IsActive = request.IsActive,
                    Metadata = request.Metadata,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                var result = await _screenRepository.CreateScreensAsync(screen);
                return new ResponseEntity<Guid>
                {
                    Result = result,
                    Success = true,
                    StatusCode = 201,
                    Message = "Screen created successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Failed to create screen. Error: {ex.Message}"
                };
            }
        }
    }
}
