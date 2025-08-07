using MediatR;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand, ResponseEntity<bool>>
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public UpdateMenuItemCommandHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var menuItem = new MenuItem
                {
                    ExtId = request.ExtId,
                    ParentItemId = request.ParentItemId,
                    Title = request.Title,
                    Icon = request.Icon,
                    SortOrder = request.SortOrder,
                    IsSeparator = request.IsSeparator,
                    ExternalUrl = request.ExternalUrl,
                    BadgeText = request.BadgeText,
                    Metadata = request.Metadata ?? "{}",
                    IsActive = request.IsActive,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var response = await _menuItemRepository.UpdateMenuItemByExtIdAsync(menuItem);
                return new ResponseEntity<bool>
                {
                    Result = response,
                    Success = response,
                    StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = response ? "Menu item updated successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error updating menu item: {ex.Message}"
                };
            }
        }
    }
}
