using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.NavigationMenus.Commands;
using UserManagement.Domain.IRepository.NavigationMenus;
using UserManagement.Domain.Models.Common;

namespace UserManagement.Application.NavigationMenus.CommandHandlers
{
    public class DeleteNavigationMenuCommandHandler
        : IRequestHandler<DeleteNavigationMenuCommand, ResponseEntity<bool>>
    {
        private readonly INavigationMenuRepository _repository;

        public DeleteNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(DeleteNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<bool>();

            try
            {
                var deleted = await _repository.DeleteAsync(request.ExtId);

                response.Result = deleted;
                response.Success = deleted;
                response.StatusCode = deleted
                    ? StatusCodes.Status200OK
                    : StatusCodes.Status404NotFound;
                response.Message = deleted
                    ? "Navigation menu deleted successfully."
                    : "Navigation menu not found or already deleted.";
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error deleting navigation menu: {ex.Message}";
            }

            return response;
        }
    }
}
