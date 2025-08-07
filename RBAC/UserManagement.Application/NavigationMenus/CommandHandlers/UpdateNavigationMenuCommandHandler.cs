using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class UpdateNavigationMenuCommandHandler : IRequestHandler<UpdateNavigationMenuCommand, ResponseEntity<bool>>
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;

        public UpdateNavigationMenuCommandHandler(INavigationMenuRepository navigationMenuRepository)
        {
            _navigationMenuRepository = navigationMenuRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<bool>();

            try
            {
                var navigationMenuEntity = await _navigationMenuRepository.GetNavigationMenuByExtIdAsync(request.ExtId);

                if (navigationMenuEntity == null || navigationMenuEntity.IsDeleted)
                {
                    response.Result = false;
                    response.Success = false;
                    response.StatusCode = StatusCodes.Status404NotFound;
                    response.Message = "Navigation menu not found or already deleted.";
                    return response;
                }

                navigationMenuEntity.Name = request.Name;
                navigationMenuEntity.Code = request.Code;
                navigationMenuEntity.Description = request.Description;
                navigationMenuEntity.MenuType = request.MenuType;
                navigationMenuEntity.UpdatedAt = DateTime.UtcNow;

                var updateNavigationMenu = await _navigationMenuRepository.UpdateNavigationMenuByExtIdAsync(navigationMenuEntity);

                return new ResponseEntity<bool>
                {
                    Result = updateNavigationMenu,
                    Success = updateNavigationMenu,
                    StatusCode = updateNavigationMenu ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError,
                    Message = updateNavigationMenu ?  "Navigation menu updated successfully.": "Failed to update navigation menu."
                };
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error updating navigation menu: {ex.Message}";
            }

            return response;
        }
    }
}

