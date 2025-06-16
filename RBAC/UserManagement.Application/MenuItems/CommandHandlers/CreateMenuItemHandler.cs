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
    public class CreateMenuItemHandler : IRequestHandler<CreateMenuItemCommand, Guid>
    {
        private readonly IMenuItemRepository _repo;

        public CreateMenuItemHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<Guid> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
        {
            return await _repo.CreateAsync(request.MenuItem);
        }
    }
}
