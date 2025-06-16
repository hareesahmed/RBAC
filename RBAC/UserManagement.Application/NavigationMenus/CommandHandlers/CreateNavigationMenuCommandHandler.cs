using Dapper;
using MediatR;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class CreateNavigationMenuCommandHandler : IRequestHandler<CreateNavigationMenuCommand, Guid>
    {
        private readonly INavigationMenuRepository _repository;

        public CreateNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var entity = new NavigationMenu
            {
                Id = Guid.NewGuid(),
                OrganizationId = request.OrganizationId,
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                MenuType = request.MenuType,
                IsActive = true,
                IsDeleted = false,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            return await _repository.CreateAsync(entity);
        }
    }
}
