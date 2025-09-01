using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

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

            if (!response)
            {
                throw new KeyNotFoundException("Menu item not found.");
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Menu item updated successfully"
            };
        }
    }
}
