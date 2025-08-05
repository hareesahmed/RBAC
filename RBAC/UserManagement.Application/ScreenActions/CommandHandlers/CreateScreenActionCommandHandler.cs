using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Common;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.ScreenActions.CommandHandlers
{
    public class CreateScreenActionCommandHandler : IRequestHandler<CreateScreenActionCommand, ResponseEntity<Guid>>
    {
        private readonly IScreenActionRepository _repository;

        public CreateScreenActionCommandHandler(IScreenActionRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseEntity<Guid>> Handle(CreateScreenActionCommand request, CancellationToken cancellationToken)
        {
            try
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
                    IsDangerous = request.IsDangerous,
                    RequiresConfirmation = request.RequiresConfirmation,
                    SortOrder = request.SortOrder,
                    IsActive = request.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                var id = await _repository.CreateScreenActionsAsync(screen);
                return new ResponseEntity<Guid>
                {
                    Success = true,
                    StatusCode = 201,
                    Result = id,
                    Message = "Screen action created successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseEntity<Guid>
                {
                    Success = false,
                    StatusCode = 500,
                    Message = $"Failed to create screen action. Error: {ex.Message}"
                };
            }
        }
    }
}