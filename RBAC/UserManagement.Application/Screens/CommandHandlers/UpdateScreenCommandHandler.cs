using MediatR;
using UserManagement.Application.Screens.Commands;
using UserManagement.Domain.IRepository;
using UserManagement.Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Models.Entity;

namespace UserManagement.Application.Screens.CommandHandlers
{
    public class UpdateScreenCommandHandler : IRequestHandler<UpdateScreenCommand, bool>
    {
        private readonly IScreenRepository _repository;
        public UpdateScreenCommandHandler(IScreenRepository repository) => _repository = repository;
        public async Task<bool> Handle(UpdateScreenCommand request, CancellationToken cancellationToken)
        {
            var entity = new Screen
            {

                ExtId = request.ExtId,
                MicroserviceId = request.MicroserviceId,
                Name = request.Name,
                Code = request.Code,
                DisplayName = request.DisplayName,
                Description = request.Description,
                ScreenType = request.ScreenType,
                RoutePath = request.RoutePath,
                ParentScreenId = request.ParentScreenId,
                Icon = request.Icon,
                SortOrder = request.SortOrder,
                IsMenuItem = request.IsMenuItem,
                IsActive = request.IsActive,
                Metadata = request.Metadata,
                CreatedAt = request.CreatedAt,
                UpdatedAt = DateTime.UtcNow
            };
            return await _repository.UpdateScreensAsync(entity);
        }
    }

}
