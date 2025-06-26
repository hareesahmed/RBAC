using MediatR;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.ScreenActions.CommandHandlers
{
    public class CreateScreenActionCommandHandler : IRequestHandler<CreateScreenActionCommand, Guid>
    {
        private readonly IScreenActionRepository _repository;

        public CreateScreenActionCommandHandler(IScreenActionRepository repository)
        {
            _repository = repository;
        }
        public async Task<Guid> Handle(CreateScreenActionCommand request, CancellationToken cancellationToken)
        {
            var screen = new ScreenAction
            {
                ExtId = Guid.NewGuid(),
                ScreenId = request.ScreenId,
                Name = request.Name,
                Code = request.Code,
                Description = request.Description,
                ActionType = request.ActionType,
                ButtonText = request.ButtonText,
                Icon = request.Icon,
                IsDangerous=request.IsDangerous,
                RequiresConfirmation=request.RequiresConfirmation,
                SortOrder=request.SortOrder,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.CreateScreenActionsAsync(screen);
        }
    }
}
