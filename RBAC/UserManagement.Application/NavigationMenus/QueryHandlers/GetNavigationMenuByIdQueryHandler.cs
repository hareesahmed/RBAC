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
    public class GetNavigationMenuByIdQueryHandler : IRequestHandler<GetNavigationMenuByIdQuery, ResponseEntity<NavigationMenu?>>
    {
        private readonly INavigationMenuRepository _repository;

        public GetNavigationMenuByIdQueryHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<NavigationMenu?>> Handle(GetNavigationMenuByIdQuery request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<NavigationMenu?>();

            try
            {
                var result = await _repository.GetByIdAsync(request.ExtId);

                response.Result = result;
                response.Success = result != null;
                response.StatusCode = result != null ? StatusCodes.Status200OK : StatusCodes.Status404NotFound;
                response.Message = result != null ? "Navigation menu retrieved successfully." : "Navigation menu not found.";
            }
            catch (Exception ex)
            {
                response.Result = null;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error occurred: {ex.Message}";
            }

            return response;
        }
    }
}
