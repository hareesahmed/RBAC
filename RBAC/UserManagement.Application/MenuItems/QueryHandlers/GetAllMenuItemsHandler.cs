using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.MenuItems.QueryHandlers
{
    public class GetAllMenuItemsQueryHandler : IRequestHandler<GetAllMenuItemsQuery, ResponseEntity<IEnumerable<MenuItem>>>
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public GetAllMenuItemsQueryHandler(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public async Task<ResponseEntity<IEnumerable<MenuItem>>> Handle(GetAllMenuItemsQuery request, CancellationToken cancellationToken)
        {
            var response = await _menuItemRepository.GetAllMenuItemAsync();

            return new ResponseEntity<IEnumerable<MenuItem>>
            {
                Result = response,
                StatusCode =StatusCodes.Status200OK,
                Success = true,
                Message = "Menu items retrieved successfully"
            };
        }
    }
}
