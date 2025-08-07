using MediatR;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.MenuItems.QueryHandlers
{
    public class GetMenuItemByIdQueryHandler : IRequestHandler<GetMenuItemByextIdQuery, ResponseEntity<MenuItem>>
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public GetMenuItemByIdQueryHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public async Task<ResponseEntity<MenuItem>> Handle(GetMenuItemByextIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _menuItemRepository.GetMenuItemByExtId(request.ExtId);

                return new ResponseEntity<MenuItem>
                {
                    Result = result,
                    StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Success = result != null,
                    Message = result != null ? "Menu item retrieved successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<MenuItem>
                {
                    Result = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Success = false,
                    Message = $"Error retrieving menu item: {ex.Message}"
                };
            }
        }
    }
}
