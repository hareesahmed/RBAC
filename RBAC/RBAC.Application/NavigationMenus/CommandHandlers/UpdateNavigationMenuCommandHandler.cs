using MediatR;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class UpdateNavigationMenuCommandHandler : IRequestHandler<UpdateNavigationMenuCommand, bool>
    {
        private readonly INavigationMenuRepository _repository;

        public UpdateNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(UpdateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id);
            if (entity == null || entity.IsDeleted) return false;

            entity.Name = request.Name;
            entity.Code = request.Code;
            entity.Description = request.Description;
            entity.MenuType = request.MenuType;
            entity.UpdatedAt = DateTimeOffset.UtcNow;

            return await _repository.UpdateAsync(entity);
        }
    }
}
