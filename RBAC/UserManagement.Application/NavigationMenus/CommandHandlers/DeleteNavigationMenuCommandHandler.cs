using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class DeleteNavigationMenuCommandHandler: IRequestHandler<DeleteNavigationMenuCommand, ResponseEntity<bool>>
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;

        public DeleteNavigationMenuCommandHandler(INavigationMenuRepository navigationMenuRepository)
        {
            _navigationMenuRepository = navigationMenuRepository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteNavigationMenuCommand request, CancellationToken cancellationToken)
        {

            try
            {
                var response = await _navigationMenuRepository.DeleteNavigationMenuByExtIdAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = response,
                    Success = response,
                    StatusCode = response ? StatusCodes.Status200OK : StatusCodes.Status404NotFound,
                    Message = response ? "Navigation menu deleted successfully." : "Navigation menu not found or already deleted.",
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error deleting navigation menu: {ex.Message}"
                };
            }
        }
    }
}
