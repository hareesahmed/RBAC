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
    public class DeleteNavigationMenuCommandHandler : IRequestHandler<DeleteNavigationMenuCommand, bool>
    {
        private readonly INavigationMenuRepository _repository;

        public DeleteNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteAsync(request.ExtId);
        }
    }
}
