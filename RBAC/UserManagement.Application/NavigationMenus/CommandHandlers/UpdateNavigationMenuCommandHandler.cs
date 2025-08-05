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
    public class UpdateNavigationMenuCommandHandler : IRequestHandler<UpdateNavigationMenuCommand, ResponseEntity<bool>>
    {
        private readonly INavigationMenuRepository _repository;

        public UpdateNavigationMenuCommandHandler(INavigationMenuRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateNavigationMenuCommand request, CancellationToken cancellationToken)
        {
            var response = new ResponseEntity<bool>();

            try
            {
                var entity = await _repository.GetByIdAsync(request.ExtId);

                if (entity == null || entity.IsDeleted)
                {
                    response.Result = false;
                    response.Success = false;
                    response.StatusCode = StatusCodes.Status404NotFound;
                    response.Message = "Navigation menu not found or already deleted.";
                    return response;
                }

                entity.Name = request.Name;
                entity.Code = request.Code;
                entity.Description = request.Description;
                entity.MenuType = request.MenuType;
                entity.UpdatedAt = DateTime.UtcNow;

                var updated = await _repository.UpdateAsync(entity);

                response.Result = updated;
                response.Success = updated;
                response.StatusCode = updated ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;
                response.Message = updated
                    ? "Navigation menu updated successfully."
                    : "Failed to update navigation menu.";
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Success = false;
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.Message = $"Error updating navigation menu: {ex.Message}";
            }

            return response;
        }
    }
}

