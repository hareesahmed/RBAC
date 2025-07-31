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
    public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand, ResponseEntity<bool>>
    {
        private readonly IMenuItemRepository _repository;

        public UpdateMenuItemCommandHandler(IMenuItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var menuItem = new MenuItem
                {
                    Ext_Id = request.ExtId,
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

                var result = await _repository.UpdateAsync(menuItem);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    StatusCode = result ? 200 : 404,
                    Message = result ? "Menu item updated successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error updating menu item: {ex.Message}"
                };
            }
        }
    }
}
