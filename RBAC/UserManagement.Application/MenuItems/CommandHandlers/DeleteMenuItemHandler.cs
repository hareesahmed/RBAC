using MediatR;
using UserManagement.Application.MenuItems.Commands;
using UserManagement.Domain.IRepository.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.MenuItems.CommandHandlers
{
    public class DeleteMenuItemHandler : IRequestHandler<DeleteMenuItemCommand, ResponseEntity<bool>>
    {
        private readonly IMenuItemRepository _repo;

        public DeleteMenuItemHandler(IMenuItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repo.DeleteAsync(request.ExtId);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    StatusCode = result ? 200 : 404,
                    Message = result ? "Menu item deleted successfully" : "Menu item not found"
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    StatusCode = 500,
                    Success = false,
                    Message = $"Error deleting menu item: {ex.Message}"
                };
            }
        }
    }
}
