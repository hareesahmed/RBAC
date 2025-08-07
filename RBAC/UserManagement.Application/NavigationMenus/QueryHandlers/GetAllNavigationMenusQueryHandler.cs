using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.NavigationMenus.QueryHandlers
{
    public class GetAllNavigationMenusQueryHandler : IRequestHandler<GetAllNavigationMenusQuery, ResponseEntity<IEnumerable<NavigationMenu>>>
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;

        public GetAllNavigationMenusQueryHandler(INavigationMenuRepository navigationMenuRepository)
        {
            _navigationMenuRepository = navigationMenuRepository;
        }

        public async Task<ResponseEntity<IEnumerable<NavigationMenu>>> Handle(GetAllNavigationMenusQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _navigationMenuRepository.GetAllNavigationMenuAsync();

                return new ResponseEntity<IEnumerable<NavigationMenu>>
                {
                    Result = response,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Navigation menus retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<NavigationMenu>>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving navigation menus: {ex.Message}"
                };
            }
        }
    }
}
