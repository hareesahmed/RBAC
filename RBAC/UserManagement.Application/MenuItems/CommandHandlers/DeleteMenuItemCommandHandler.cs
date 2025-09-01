using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class DeleteMenuItemCommandHandler : IRequestHandler<DeleteMenuItemCommand, ResponseEntity<bool>>
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public DeleteMenuItemCommandHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
        {
            var menuItemResponse = await _menuItemRepository.DeleteMenuItemByExtIdAsync(request.ExtId);

            if (!menuItemResponse)
            {
                throw new KeyNotFoundException("Menu item not found.");
            }

            return new ResponseEntity<bool>
            {
                Result = true,
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Message = "Menu item deleted successfully"
            };
        }
    }
}
