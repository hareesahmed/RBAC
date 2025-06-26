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
    public class GetNavigationMenuByIdQueryHandler : IRequestHandler<GetNavigationMenuByIdQuery, NavigationMenu>
    {
        private readonly INavigationMenuRepository _repository;

        public GetNavigationMenuByIdQueryHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<NavigationMenu> Handle(GetNavigationMenuByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetByIdAsync(request.ExtId);
        }
    }
}
