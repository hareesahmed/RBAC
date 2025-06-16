using MediatR;
using RBAC.Application.Screens.Commands;
using RBAC.Domain.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RBAC.Application.Screens.CommandHandlers
{
    public class DeleteScreenCommandHandler : IRequestHandler<DeleteScreenCommand, bool>
    {
        private readonly IScreenRepository _repository;
        public DeleteScreenCommandHandler(IScreenRepository repository) => _repository = repository;

        public async Task<bool> Handle(DeleteScreenCommand request, CancellationToken cancellationToken) =>
            await _repository.DeleteScreensAsync(request.Id);
    }

}
