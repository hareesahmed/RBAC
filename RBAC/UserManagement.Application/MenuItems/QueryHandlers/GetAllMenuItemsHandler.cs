using MediatR;
using UserManagement.Application.MenuItems.Queries;
using UserManagement.Domain.IRepository.MenuItems;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.QueryHandlers
{
    public class GetAllMenuItemsQueryHandler : IRequestHandler<GetAllMenuItemsQuery, ResponseEntity<IEnumerable<MenuItem>>>
    {
        private readonly IMenuItemRepository _repository;

        public GetAllMenuItemsQueryHandler(IMenuItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<IEnumerable<MenuItem>>> Handle(GetAllMenuItemsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetAllAsync();

                return new ResponseEntity<IEnumerable<MenuItem>>
                {
                    Result = result,
                    StatusCode = 200,
                    Success = true,
                    Message = "Menu items retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<IEnumerable<MenuItem>>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving menu items: {ex.Message}"
                };
            }
        }
    }
}
