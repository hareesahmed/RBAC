using MediatR;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class UpdateMenuItemHandler : IRequestHandler<UpdateMenuItemCommand, bool>
    {
        private readonly IMenuItemRepository _repo;

        public UpdateMenuItemHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
        {
            return await _repo.UpdateAsync(request.MenuItem);
        }
    }
}
