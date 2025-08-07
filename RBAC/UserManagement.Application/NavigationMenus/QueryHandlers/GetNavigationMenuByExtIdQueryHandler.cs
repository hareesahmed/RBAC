using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.NavigationMenus.QueryHandlers
{
    public class GetNavigationMenuByExtIdQueryHandler : IRequestHandler<GetNavigationMenuByExtIdQuery, ResponseEntity<NavigationMenu?>>
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;

        public GetNavigationMenuByExtIdQueryHandler(INavigationMenuRepository navigationMenuRepository)
        {
            _navigationMenuRepository = navigationMenuRepository;
        }

        public async Task<ResponseEntity<NavigationMenu?>> Handle(GetNavigationMenuByExtIdQuery request, CancellationToken cancellationToken)
        {

            try
            {
                var result = await _navigationMenuRepository.GetNavigationMenuByExtIdAsync(request.ExtId);

                return new ResponseEntity<NavigationMenu?>
                {
                    Result = result,
                    Success = result != null,
                    StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = result != null ? "Navigation menu retrieved successfully." : "Navigation menu not found."
                };
               
            }
            catch (Exception ex)
            {
                return new ResponseEntity<NavigationMenu?>
                {
                   Result = null,
                   Success = false,
                   StatusCode = StatusCodes.Status500InternalServerError,
                   Message = $"Error occurred: {ex.Message}",
                }; 
            }
        }
    }
}
