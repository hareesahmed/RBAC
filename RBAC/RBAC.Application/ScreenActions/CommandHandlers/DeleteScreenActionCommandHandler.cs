using MediatR;
using RBAC.Application.ScreenActions.Commands;
using RBAC.Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.ScreenActions.CommandHandlers
{
    public class DeleteScreenActionCommandHandler : IRequestHandler<DeleteScreenActionCommand, bool>
    {
        private readonly IScreenActionRepository _repository;
        public DeleteScreenActionCommandHandler(IScreenActionRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeleteScreenActionCommand request, CancellationToken cancellationToken) =>
            await _repository.DeleteScreenActionsAsync(request.Id);
    }

}
