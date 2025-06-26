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
    public class GetMenuItemByIdQueryHandler : IRequestHandler<GetMenuItemByIdQuery, ResponseEntity<MenuItem>>
    {
        private readonly IMenuItemRepository _repository;

        public GetMenuItemByIdQueryHandler(IMenuItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<MenuItem>> Handle(GetMenuItemByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.GetByext_idAsync(request.ExtId);

                return new ResponseEntity<MenuItem>
                {
                    Result = result,
                    StatusCode = result != null ? 200 : 404,
                    Success = result != null,
                    Message = result != null ? "Menu item retrieved successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<MenuItem>
                {
                    Result = null,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error retrieving menu item: {ex.Message}"
                };
            }
        }
    }
}
