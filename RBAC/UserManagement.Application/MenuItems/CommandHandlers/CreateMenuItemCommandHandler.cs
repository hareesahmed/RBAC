using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, ResponseEntity<Guid>>
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public CreateMenuItemCommandHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var menuItem = new MenuItem
                {
                    ExtId = Guid.NewGuid(),
                    MenuId = request.MenuId,
                    ScreenId = request.ScreenId,
                    ParentItemId = request.ParentItemId,
                    Title = request.Title,
                    Icon = request.Icon,
                    SortOrder = request.SortOrder,
                    IsSeparator = request.IsSeparator,
                    ExternalUrl = request.ExternalUrl,
                    BadgeText = request.BadgeText,
                    Metadata = request.Metadata ?? "{}",
                    IsActive = request.IsActive,
                    IsDeleted = false,
                    CreatedBy = request.CreatedBy,
                    UpdatedBy = request.UpdatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var menuItemExtId = await _menuItemRepository.CreateMenuItemAsync(menuItem);
                return new ResponseEntity<Guid>
                {
                    Result = menuItemExtId,
                    StatusCode = StatusCodes.Status201Created,
                    Success = true,
                    Message = "Menu item created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error creating menu item: {ex.Message}"
                };
            }
        }
    }
}

