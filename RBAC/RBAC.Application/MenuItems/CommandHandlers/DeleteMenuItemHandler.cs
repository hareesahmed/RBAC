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
    public class DeleteMenuItemHandler : IRequestHandler<DeleteMenuItemCommand, bool>
    {
        private readonly IMenuItemRepository _repo;

        public DeleteMenuItemHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteAsync(request.Id);
        }
    }
}
