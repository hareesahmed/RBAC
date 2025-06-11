using MediatR;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.MenuItems.QueryHandlers
{
    public class GetAllMenuItemsHandler : IRequestHandler<GetAllMenuItemsQuery, IEnumerable<MenuItem>>
    {
        private readonly IMenuItemRepository _repo;

        public GetAllMenuItemsHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<MenuItem>> Handle(GetAllMenuItemsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAllAsync();
        }
    }
}
