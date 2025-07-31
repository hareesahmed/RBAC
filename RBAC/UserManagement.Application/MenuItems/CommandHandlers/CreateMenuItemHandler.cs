using MediatR;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class CreateMenuItemHandler : IRequestHandler<CreateMenuItemCommand, ResponseEntity<Guid>>
    {
        private readonly IMenuItemRepository _repo;

        public CreateMenuItemHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var menuItem = new MenuItem
                {
                    Ext_Id = Guid.NewGuid(),
                    menu_id = request.MenuId,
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
                    UpdatedBy = request.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var id = await _repo.CreateAsync(menuItem);

                return new ResponseEntity<Guid>
                {
                    Result = id,
                    StatusCode = 201,
                    Success = true,
                    Message = "Menu item created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Result = Guid.Empty,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error creating menu item: {ex.Message}"
                };
            }
        }
    }
}

