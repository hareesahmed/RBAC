using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.NavigationMenus.Queries;
using UserManagement.Domain.DTO;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.NavigationMenus.QueryHandlers
{
    public class GetAllNavigationMenusQueryHandler : IRequestHandler<GetAllNavigationMenusQuery, ResponseEntity<IEnumerable<NavigationMenu>>>
    {
        private readonly INavigationMenuRepository _repository;

        public GetAllNavigationMenusQueryHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<NavigationMenu>>> Handle(GetAllNavigationMenusQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetAllAsync();

                return new ResponseEntity<IEnumerable<NavigationMenu>>
                {
                    Result = result,
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Navigation menus retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<NavigationMenu>>
                {
                    Result = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = $"Error retrieving navigation menus: {ex.Message}"
                };
            }
        }
    }
}
