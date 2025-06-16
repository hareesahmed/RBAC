using Dapper;
using MediatR;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.DTO;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.NavigationMenus.QueryHandlers
{
    public class GetAllNavigationMenusQueryHandler : IRequestHandler<GetAllNavigationMenusQuery, IEnumerable<NavigationMenu>>
    {
        private readonly INavigationMenuRepository _repository;

        public GetAllNavigationMenusQueryHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<NavigationMenu>> Handle(GetAllNavigationMenusQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllAsync();
        }
    }
}
