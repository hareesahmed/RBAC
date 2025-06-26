using MediatR;
using UserManagement.Application.ScreenActions.Commands;
using UserManagement.Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.ScreenActions.CommandHandlers
{
    public class DeleteScreenActionCommandHandler : IRequestHandler<DeleteScreenActionCommand, bool>
    {
        private readonly IScreenActionRepository _repository;
        public DeleteScreenActionCommandHandler(IScreenActionRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeleteScreenActionCommand request, CancellationToken cancellationToken) =>
            await _repository.DeleteScreenActionsAsync(request.ExtId);
    }

}
