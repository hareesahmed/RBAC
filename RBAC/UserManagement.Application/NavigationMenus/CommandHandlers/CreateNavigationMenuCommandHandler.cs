using MediatR;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class CreateNavigationMenuCommandHandler: IRequestHandler<CreateNavigationMenuCommand, ResponseEntity<Guid>>
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;

        public CreateNavigationMenuCommandHandler(INavigationMenuRepository navigationMenuRepository)
        {
            _navigationMenuRepository = navigationMenuRepository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var navigationMenu = new NavigationMenu
            {
                ExtId = Guid.NewGuid(),
                OrganizationId = request.OrganizationId,
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                MenuType = request.MenuType,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await _navigationMenuRepository.CreateNavigationMenuAsync(navigationMenu);

            return new ResponseEntity<Guid>
            {
                Result = result,
                Success = true,
                StatusCode = StatusCodes.Status201Created,
                Message = "Navigation menu created successfully."
            };
        }
    }
}
