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
            try
            {
                var menyItemResponse = await _menuItemRepository.DeleteMenuItemByExtIdAsync(request.ExtId);
                return new ResponseEntity<bool>
                {
                    Result = menyItemResponse,
                    Success = menyItemResponse,
                    StatusCode = menyItemResponse ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                    Message = menyItemResponse ? "Menu item deleted successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error deleting menu item: {ex.Message}"
                };
            }
        }
    }
}
