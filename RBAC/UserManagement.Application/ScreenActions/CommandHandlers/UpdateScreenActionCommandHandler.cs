using MediatR;
using RBAC.Application.ScreenActions.Commands;
using RBAC.Application.Screens.Commands;
using RBAC.Domain.IRepository;
using RBAC.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.ScreenActions.CommandHandlers
{
    public class UpdateScreenActionCommandHandler : IRequestHandler<UpdateScreenActionCommand, bool>
    {
        private readonly IScreenActionRepository _repository;
        public UpdateScreenActionCommandHandler(IScreenActionRepository repository) => _repository = repository;
        public async Task<bool> Handle(UpdateScreenActionCommand request, CancellationToken cancellationToken)
        {
            var entity = new ScreenAction
            {

                Id = request.Id,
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
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.UpdateScreenActionsAsync(entity);
        }
    }

}
