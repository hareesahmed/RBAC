using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.CommandHandlers
{
    public class UpdateScreenActionCommandHandler : IRequestHandler<UpdateScreenActionCommand, ResponseEntity<bool>>
    {
        private readonly IScreenActionRepository _repository;

        public UpdateScreenActionCommandHandler(IScreenActionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<bool>> Handle(UpdateScreenActionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = new ScreenAction
                {
                    ExtId = request.ExtId,
                    ScreenId = request.ScreenId,
                    Name = request.Name,
                    Code = request.Code,
                    Description = request.Description,
                    ActionType = request.ActionType,
                    ButtonText = request.ButtonText,
                    Icon = request.Icon,
                    IsDangerous = request.IsDangerous,
                    RequiresConfirmation = request.RequiresConfirmation,
                    SortOrder = request.SortOrder,
                    IsActive = request.IsActive,
                    UpdatedBy = request.UpdatedBy,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _repository.UpdateScreenActionsAsync(entity);

                return new ResponseEntity<bool>
                {
                    Result = result,
                    Success = result,
                    Message = result ? "Screen action updated successfully." : "Screen action not found or update failed.",
                    StatusCode = result ? StatusCodes.Status200OK : StatusCodes.Status404NotFound
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<bool>
                {
                    Result = false,
                    Success = false,
                    Message = $"Error updating screen action: {ex.Message}",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
