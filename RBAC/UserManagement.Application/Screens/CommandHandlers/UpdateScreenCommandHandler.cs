using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.CommandHandlers
{
    public class UpdateScreenCommandHandler : IRequestHandler<UpdateScreenCommand,ResponseEntity<bool>>
    {
        private readonly IScreenRepository _screenRepository;
        public UpdateScreenCommandHandler(IScreenRepository screenRepository) => _screenRepository = screenRepository;
        public async Task<ResponseEntity<bool>> Handle(UpdateScreenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new Screen
                {
                    ExtId = request.ExtId,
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
                    UpdatedBy = request.UpdatedBy
                };
                var result = await _screenRepository.UpdateScreensAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Screen updated successfully." : "Screen not found or update failed.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error updating screen: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }

        }
    }
}
