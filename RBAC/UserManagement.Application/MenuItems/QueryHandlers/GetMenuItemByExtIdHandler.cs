using MediatR;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using UserManagement.Domain.Models.Common;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.MenuItems.QueryHandlers
{
    public class GetMenuItemByExtIdQueryHandler : IRequestHandler<GetMenuItemByExtIdQuery, ResponseEntity<MenuItem>>
    {
        private readonly IMenuItemRepository _menuItemRepository;
        public GetMenuItemByExtIdQueryHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }
            public async Task<ResponseEntity<MenuItem>> Handle(GetMenuItemByExtIdQuery request, CancellationToken cancellationToken)
            {
                var result = await _menuItemRepository.GetMenuItemByExtId(request.ExtId);

                    if (result == null)
                    {
                        throw new KeyNotFoundException($"Menu item with ExtId '{request.ExtId}' was not found.");
                    }
                    return new ResponseEntity<MenuItem>
                        {
                            Result = result,
                            StatusCode = StatusCodes.Status200OK,
                            Success = true,
                            Message = "Menu item retrieved successfully"
                        };
          }
    }
}
